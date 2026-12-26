using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    public enum AIState
    {
        Patrol,
        Chase,
        Knockback
    }

    private const int DefaultGroundMask = (1 << 0) | (1 << 7);

    [Header("Target")]
    [SerializeField] private Transform playerTarget;

    [Header("Patrol & Chase FSM")]
    [SerializeField] private bool enableIdlePatrol = true;
    [SerializeField] private float patrolSpeed = 1.25f;
    [SerializeField] private float moveSpeed = 2.15f;
    [SerializeField] private float stopDistance = 0.85f;
    [SerializeField] private float detectionRange = 6.5f;
    [SerializeField] private float maxVerticalChaseDelta = 2.8f;
    [SerializeField] private float alertMemoryDuration = 2.4f;

    [Header("Wall & Cliff-Edge Sensors")]
    [SerializeField] private LayerMask groundLayers = DefaultGroundMask;
    [SerializeField] private bool checkWalls = true;
    [SerializeField] private bool checkCliffEdges = true;
    [SerializeField] private float wallCheckDistance = 0.55f;
    [SerializeField] private float cliffCheckForwardOffset = 0.42f;
    [SerializeField] private float cliffCheckDownDistance = 0.90f;
    [SerializeField] private float turnAroundCooldown = 0.35f;
    [SerializeField] private float edgePauseDuration = 0.25f;

    [Header("Slime Organic Bounce")]
    [SerializeField] private float idlePulseSpeed = 3.2f;
    [SerializeField] private float moveBounceSpeed = 8.5f;
    [SerializeField] private float bounceAmount = 0.08f;

    [Header("Nature Slow Crowd-Control Feedback")]
    [SerializeField] private Color slowTintColor = new Color(0.55f, 0.96f, 0.58f, 1f);

    public bool IsSlowed => slowTimer > 0f;
    public AIState CurrentState => currentState;

    private static PhysicsMaterial2D enemySmoothMaterial;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private SpriteRenderer spriteRenderer;
    private Color baseColor = Color.white;
    private Vector3 baseScale;

    private AIState currentState = AIState.Patrol;
    private int patrolDirection = -1;
    private float knockbackTimer;
    private float alertTimer;
    private float turnCooldownTimer;
    private float edgePauseTimer;
    private float slowTimer;
    private float slowMultiplier = 1f;
    private bool isMovingHorizontally;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        baseScale = transform.localScale;

        if (groundLayers.value == 0)
            groundLayers = DefaultGroundMask;

        if (spriteRenderer != null)
            baseColor = spriteRenderer.color;

        ConfigureSmoothPhysics();
    }

    private void ConfigureSmoothPhysics()
    {
        if (enemySmoothMaterial == null)
        {
            enemySmoothMaterial = new PhysicsMaterial2D("Enemy_Smooth")
            {
                friction = 0.05f,
                bounciness = 0f
            };
        }

        if (rb != null)
        {
            rb.sharedMaterial = enemySmoothMaterial;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.freezeRotation = true;
        }

        if (bodyCollider != null)
            bodyCollider.sharedMaterial = enemySmoothMaterial;
    }

    private void Start()
    {
        if (playerTarget == null)
        {
            PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
            if (player != null)
                playerTarget = player.transform;
        }
    }

    public void SetTarget(Transform target)
    {
        playerTarget = target;
    }

    public void ApplyKnockback(Vector2 impulse, float stunDuration = 0.18f)
    {
        if (rb == null)
            return;

        knockbackTimer = Mathf.Max(knockbackTimer, stunDuration);
        currentState = AIState.Knockback;
        rb.linearVelocity = impulse;
    }

    public void ApplySlow(float speedMultiplier, float duration)
    {
        slowMultiplier = Mathf.Clamp(speedMultiplier, 0.15f, 1f);
        slowTimer = Mathf.Max(slowTimer, duration);

        if (spriteRenderer != null)
            spriteRenderer.color = slowTintColor;
    }

    private void Update()
    {
        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f)
            {
                slowTimer = 0f;
                slowMultiplier = 1f;
                if (spriteRenderer != null)
                    spriteRenderer.color = baseColor;
            }
        }

        if (knockbackTimer > 0f)
            return;

        float activeSlow = slowTimer > 0f ? slowMultiplier : 1f;
        float speed = (isMovingHorizontally ? moveBounceSpeed : idlePulseSpeed) * activeSlow;
        float amp = isMovingHorizontally ? bounceAmount : bounceAmount * 0.45f;
        float wave = Mathf.Sin(Time.time * speed) * amp;
        transform.localScale = new Vector3(
            baseScale.x * (1f - wave),
            baseScale.y * (1f + wave),
            baseScale.z
        );
    }

    private void FixedUpdate()
    {
        turnCooldownTimer = Mathf.Max(0f, turnCooldownTimer - Time.fixedDeltaTime);
        edgePauseTimer = Mathf.Max(0f, edgePauseTimer - Time.fixedDeltaTime);

        if (knockbackTimer > 0f)
        {
            knockbackTimer = Mathf.Max(0f, knockbackTimer - Time.fixedDeltaTime);
            isMovingHorizontally = false;
            if (knockbackTimer <= 0f)
                currentState = AIState.Patrol;
            return;
        }

        bool seesPlayer = CheckPlayerInRange(out float distanceX);
        if (seesPlayer)
        {
            alertTimer = alertMemoryDuration;
            currentState = AIState.Chase;
        }
        else if (currentState == AIState.Chase)
        {
            alertTimer -= Time.fixedDeltaTime;
            if (alertTimer <= 0f)
                currentState = AIState.Patrol;
        }

        if (currentState == AIState.Chase && playerTarget != null)
            ExecuteChase(distanceX);
        else
            ExecutePatrol();
    }

    private bool CheckPlayerInRange(out float distanceX)
    {
        distanceX = 0f;
        if (playerTarget == null)
            return false;

        distanceX = playerTarget.position.x - rb.position.x;
        float distanceY = Mathf.Abs(playerTarget.position.y - rb.position.y);
        return Mathf.Abs(distanceX) <= detectionRange && distanceY <= maxVerticalChaseDelta;
    }

    private void ExecuteChase(float distanceX)
    {
        if (Mathf.Abs(distanceX) <= stopDistance)
        {
            HaltHorizontal();
            return;
        }

        int desiredDir = distanceX >= 0f ? 1 : -1;

        if (IsBlockedAhead(desiredDir))
        {
            HaltHorizontal();
            if (spriteRenderer != null)
                spriteRenderer.flipX = desiredDir < 0;
            return;
        }

        patrolDirection = desiredDir;
        MoveHorizontal(desiredDir, moveSpeed);
    }

    private void ExecutePatrol()
    {
        if (!enableIdlePatrol)
        {
            HaltHorizontal();
            return;
        }

        if (edgePauseTimer > 0f)
        {
            HaltHorizontal();
            return;
        }

        if (IsBlockedAhead(patrolDirection) && turnCooldownTimer <= 0f)
        {
            patrolDirection = -patrolDirection;
            turnCooldownTimer = turnAroundCooldown;
            edgePauseTimer = edgePauseDuration;
            HaltHorizontal();
            if (spriteRenderer != null)
                spriteRenderer.flipX = patrolDirection < 0;
            return;
        }

        MoveHorizontal(patrolDirection, patrolSpeed);
    }

    private void MoveHorizontal(int dir, float baseSpeed)
    {
        float activeSpeed = baseSpeed * (slowTimer > 0f ? slowMultiplier : 1f);
        rb.linearVelocity = new Vector2(dir * activeSpeed, rb.linearVelocity.y);
        isMovingHorizontally = true;

        if (spriteRenderer != null)
            spriteRenderer.flipX = dir < 0;
    }

    private void HaltHorizontal()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        isMovingHorizontally = false;
    }

    private bool IsBlockedAhead(int dir)
    {
        Bounds bounds = bodyCollider != null
            ? bodyCollider.bounds
            : new Bounds(transform.position + Vector3.up * 0.35f, new Vector3(0.65f, 0.65f, 0.1f));

        if (checkWalls)
        {
            Vector2 wallOrigin = new Vector2(bounds.center.x, bounds.center.y);
            RaycastHit2D wallHit = Physics2D.Raycast(wallOrigin, new Vector2(dir, 0f), bounds.extents.x + wallCheckDistance, groundLayers);
            if (wallHit.collider != null && wallHit.collider != bodyCollider && !wallHit.collider.isTrigger)
                return true;
        }

        if (checkCliffEdges && Mathf.Abs(rb.linearVelocity.y) < 1.5f)
        {
            Vector2 cliffOrigin = new Vector2(bounds.center.x + dir * (bounds.extents.x + cliffCheckForwardOffset), bounds.min.y + 0.15f);
            RaycastHit2D groundAhead = Physics2D.Raycast(cliffOrigin, Vector2.down, cliffCheckDownDistance, groundLayers);
            if (groundAhead.collider == null)
                return true;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D col = bodyCollider != null ? bodyCollider : GetComponent<Collider2D>();
        Bounds bounds = col != null
            ? col.bounds
            : new Bounds(transform.position + Vector3.up * 0.35f, new Vector3(0.65f, 0.65f, 0.1f));

        Gizmos.color = currentState == AIState.Chase ? Color.red : Color.yellow;
        Gizmos.DrawWireSphere(bounds.center, detectionRange);

        int dir = patrolDirection == 0 ? -1 : patrolDirection;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(bounds.center, bounds.center + new Vector3(dir * (bounds.extents.x + wallCheckDistance), 0f, 0f));

        Vector3 cliffOrigin = new Vector3(bounds.center.x + dir * (bounds.extents.x + cliffCheckForwardOffset), bounds.min.y + 0.15f, 0f);
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(cliffOrigin, cliffOrigin + Vector3.down * cliffCheckDownDistance);
    }
}
