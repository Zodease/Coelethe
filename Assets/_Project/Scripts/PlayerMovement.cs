using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private const int DefaultGroundMask = (1 << 0) | (1 << 7);

    [Header("Movement (Run by Default; Hold Shift or Press C to Walk)")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float walkSpeed = 2.6f;
    [SerializeField] private float acceleration = 52f;
    [SerializeField] private float deceleration = 64f;

    [Header("Jump & Gravity Feel")]
    [SerializeField] private float jumpForce = 15.6f;
    [SerializeField] private float fallGravityMultiplier = 2.15f;
    [SerializeField] private float jumpCutMultiplier = 2.4f;
    [SerializeField] private float apexVelocityThreshold = 1.8f;
    [SerializeField] private float apexGravityMultiplier = 0.65f;
    [SerializeField] private float maxFallSpeed = 18f;
    [SerializeField] private float coyoteTime = 0.14f;
    [SerializeField] private float jumpBufferTime = 0.14f;
    [SerializeField] private float oneWayDropDuration = 0.30f;

    [Header("Collision & Ground Detection")]
    [SerializeField] private LayerMask groundLayers = DefaultGroundMask;
    [SerializeField] private float groundCheckDistance = 0.14f;
    [SerializeField] private float groundCheckWidthInset = 0.08f;
    [SerializeField] private bool autoConfigureSmoothCollider = true;
    [SerializeField] private Vector2 targetCapsuleSize = new Vector2(0.48f, 1.42f);
    [SerializeField] private Vector2 targetCapsuleOffset = new Vector2(0f, 0.71f);

    [Header("Movement VFX")]
    [SerializeField] private float runDustInterval = 0.26f;

    public bool IsFacingLeft => spriteRenderer != null && spriteRenderer.flipX;
    public bool IsGrounded => isGrounded;
    public bool IsWalkHeld => isWalking;
    public bool IsWalking => isWalking;
    public bool IsMovingHorizontally => Mathf.Abs(moveInput) > 0.01f;

    private static PhysicsMaterial2D frictionlessMaterial;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private float baseGravityScale = 3f;
    private float moveInput;
    private float coyoteCounter;
    private float jumpBufferCounter;
    private float knockbackTimer;
    private float attackStepTimer;
    private float attackStepSpeedX;
    private float runDustTimer;
    private float previousVelocityY;

    private bool isGrounded;
    private bool wasGrounded;
    private bool jumpHeld;
    private bool walkHeld;
    private bool walkToggled;
    private bool isWalking;

    private bool hasIsMovingParam;
    private bool hasIsWalkingParam;
    private bool hasIsRunningParam;
    private bool hasAirSpeedParam;
    private bool hasGroundedParam;

    private readonly Collider2D[] groundHits = new Collider2D[8];

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();

        if (groundLayers.value == 0)
            groundLayers = DefaultGroundMask;

        ConfigureSmoothCollisions();

        if (rb != null && rb.gravityScale > 0f)
            baseGravityScale = rb.gravityScale;

        Transform visual = transform.Find("Visual");

        if (visual != null)
        {
            spriteRenderer = visual.GetComponent<SpriteRenderer>();
            animator = visual.GetComponent<Animator>();
        }

        if (spriteRenderer == null)
            Debug.LogError("PlayerMovement: SpriteRenderer not found on Visual!", this);

        if (animator == null)
            Debug.LogError("PlayerMovement: Animator not found on Visual!", this);
        else
            CacheAnimatorParameters();
    }

    private void ConfigureSmoothCollisions()
    {
        if (frictionlessMaterial == null)
        {
            frictionlessMaterial = new PhysicsMaterial2D("Player_Frictionless")
            {
                friction = 0f,
                bounciness = 0f
            };
        }

        if (rb != null)
        {
            rb.sharedMaterial = frictionlessMaterial;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.freezeRotation = true;
        }

        if (bodyCollider != null)
        {
            bodyCollider.sharedMaterial = frictionlessMaterial;

            if (autoConfigureSmoothCollider && bodyCollider is CapsuleCollider2D capsule)
            {

                if (capsule.size.x < 0.40f)
                {
                    capsule.direction = CapsuleDirection2D.Vertical;
                    capsule.size = targetCapsuleSize;
                    capsule.offset = targetCapsuleOffset;
                }
            }
        }
    }

    private void Start()
    {
        CacheAnimatorParameters();
        wasGrounded = CheckGrounded();
        isGrounded = wasGrounded;
    }

    private void CacheAnimatorParameters()
    {
        hasIsMovingParam = HasParameter("IsMoving", AnimatorControllerParameterType.Bool);
        hasIsWalkingParam = HasParameter("IsWalking", AnimatorControllerParameterType.Bool);
        hasIsRunningParam = HasParameter("IsRunning", AnimatorControllerParameterType.Bool);
        hasAirSpeedParam = HasParameter("AirSpeed", AnimatorControllerParameterType.Float);
        hasGroundedParam = HasParameter("Grounded", AnimatorControllerParameterType.Bool);
    }

    private bool HasParameter(string paramName, AnimatorControllerParameterType paramType)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return false;

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == paramName && param.type == paramType)
                return true;
        }

        return false;
    }

    public void ApplyKnockback(Vector2 impulse, float stunDuration = 0.16f)
    {
        if (rb == null)
            return;

        knockbackTimer = Mathf.Max(knockbackTimer, stunDuration);
        rb.linearVelocity = impulse;
    }

    public void ApplyAttackStep(float forwardSpeed, float duration = 0.11f)
    {
        if (rb == null || !isGrounded || knockbackTimer > 0f)
            return;

        float dir = IsFacingLeft ? -1f : 1f;
        attackStepSpeedX = dir * forwardSpeed;
        attackStepTimer = Mathf.Max(attackStepTimer, duration);
    }

    public void TeleportTo(Vector3 destination)
    {
        transform.position = destination;
        if (rb != null)
        {
            rb.position = destination;
            rb.linearVelocity = Vector2.zero;
        }
        knockbackTimer = 0f;
        jumpBufferCounter = 0f;
    }

    private bool ReadDownHeld()
    {
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            return true;

        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.sKey.isPressed || kb.downArrowKey.isPressed))
            return true;

        Gamepad pad = Gamepad.current;
        if (pad != null && (pad.leftStick.y.ReadValue() < -0.55f || pad.dpad.down.isPressed))
            return true;

        return false;
    }

    private bool TryDropThroughOneWayPlatform()
    {
        if (bodyCollider == null)
            return false;

        GetGroundCheckBox(out Vector2 boxCenter, out Vector2 boxSize);
        ContactFilter2D filter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = groundLayers,
            useTriggers = false
        };

        int hitCount = Physics2D.OverlapBox(boxCenter, boxSize, 0f, filter, groundHits);
        bool droppedAny = false;

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hit = groundHits[i];
            if (hit == null || hit.transform == transform || hit.transform.IsChildOf(transform))
                continue;

            PlatformEffector2D effector = hit.GetComponent<PlatformEffector2D>();
            if (effector != null && effector.useOneWay)
            {
                StartCoroutine(TemporarilyIgnorePlatform(hit));
                droppedAny = true;
            }
        }

        if (droppedAny)
        {
            isGrounded = false;
            coyoteCounter = 0f;
            jumpBufferCounter = 0f;
            if (rb != null && rb.linearVelocity.y > -2.5f)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, -2.5f);
        }

        return droppedAny;
    }

    private System.Collections.IEnumerator TemporarilyIgnorePlatform(Collider2D platformCollider)
    {
        if (bodyCollider == null || platformCollider == null)
            yield break;

        Physics2D.IgnoreCollision(bodyCollider, platformCollider, true);
        yield return new WaitForSeconds(oneWayDropDuration);
        if (bodyCollider != null && platformCollider != null)
            Physics2D.IgnoreCollision(bodyCollider, platformCollider, false);
    }

    private float ReadHorizontalInput()
    {
        float h = Input.GetAxisRaw("Horizontal");

        Keyboard kb = Keyboard.current;
        if (kb != null && Mathf.Abs(h) < 0.01f)
        {
            bool left = kb.aKey.isPressed || kb.leftArrowKey.isPressed;
            bool right = kb.dKey.isPressed || kb.rightArrowKey.isPressed;
            if (left && !right) h = -1f;
            else if (right && !left) h = 1f;
        }

        Gamepad pad = Gamepad.current;
        if (pad != null && Mathf.Abs(h) < 0.15f)
        {
            float stickX = pad.leftStick.x.ReadValue();
            if (Mathf.Abs(stickX) > 0.2f)
                h = Mathf.Clamp(stickX, -1f, 1f);
            else if (pad.dpad.left.isPressed)
                h = -1f;
            else if (pad.dpad.right.isPressed)
                h = 1f;
        }

        return h;
    }

    private bool ReadJumpPressedThisFrame()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            return true;

        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame))
            return true;

        Gamepad pad = Gamepad.current;
        if (pad != null && pad.buttonSouth.wasPressedThisFrame)
            return true;

        return false;
    }

    private bool ReadJumpHeld()
    {
        if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            return true;

        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.isPressed || kb.wKey.isPressed || kb.upArrowKey.isPressed))
            return true;

        Gamepad pad = Gamepad.current;
        if (pad != null && pad.buttonSouth.isPressed)
            return true;

        return false;
    }

    private bool ReadWalkHeld()
    {
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            return true;

        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed))
            return true;

        Gamepad pad = Gamepad.current;
        if (pad != null && pad.leftShoulder.isPressed)
            return true;

        return false;
    }

    private bool ReadWalkTogglePressedThisFrame()
    {
        if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.CapsLock))
            return true;

        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.cKey.wasPressedThisFrame || kb.capsLockKey.wasPressedThisFrame))
            return true;

        return false;
    }

    private Vector3 GetFootPosition()
    {
        if (bodyCollider != null)
        {
            Bounds b = bodyCollider.bounds;
            return new Vector3(b.center.x, b.min.y + 0.04f, transform.position.z);
        }

        return transform.position;
    }

    private void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
            return;

        if (ReadWalkTogglePressedThisFrame())
            walkToggled = !walkToggled;

        moveInput = ReadHorizontalInput();
        jumpHeld = ReadJumpHeld();
        walkHeld = ReadWalkHeld();
        isWalking = walkHeld ^ walkToggled;

        bool movingOnGround = isGrounded && Mathf.Abs(moveInput) > 0.01f;

        if (movingOnGround && !isWalking)
        {
            runDustTimer -= Time.deltaTime;
            if (runDustTimer <= 0f)
            {
                NatureVfxFactory.SpawnDustPuff(GetFootPosition(), count: 3, upwardBias: 0.25f);
                runDustTimer = runDustInterval;
            }
        }
        else
        {
            runDustTimer = 0.08f;
        }

        if (animator != null)
        {
            if (hasIsMovingParam)
                animator.SetBool("IsMoving", movingOnGround);

            if (hasIsWalkingParam)
                animator.SetBool("IsWalking", movingOnGround && isWalking);

            if (hasIsRunningParam)
                animator.SetBool("IsRunning", movingOnGround && !isWalking);

            if (hasAirSpeedParam)
                animator.SetFloat("AirSpeed", rb.linearVelocity.y);

            if (hasGroundedParam)
                animator.SetBool("Grounded", isGrounded);
        }

        if (ReadJumpPressedThisFrame())
        {
            if (isGrounded && ReadDownHeld() && TryDropThroughOneWayPlatform())
            {
                jumpBufferCounter = 0f;
            }
            else
            {
                jumpBufferCounter = jumpBufferTime;
            }
        }
        else
        {
            jumpBufferCounter = Mathf.Max(0f, jumpBufferCounter - Time.deltaTime);
        }

        if (knockbackTimer <= 0f && Mathf.Abs(moveInput) > 0.01f && spriteRenderer != null)
            spriteRenderer.flipX = moveInput < 0f;
    }

    private void FixedUpdate()
    {
        wasGrounded = isGrounded;
        isGrounded = CheckGrounded();

        if (!wasGrounded && isGrounded && previousVelocityY < -3.5f)
            NatureVfxFactory.SpawnDustPuff(GetFootPosition(), count: 7, upwardBias: 0.22f);

        if (knockbackTimer > 0f)
        {
            knockbackTimer = Mathf.Max(0f, knockbackTimer - Time.fixedDeltaTime);
            ApplyVerticalPhysics();
            previousVelocityY = rb.linearVelocity.y;
            return;
        }

        float activeSpeed = isWalking ? walkSpeed : moveSpeed;
        float targetSpeed = moveInput * activeSpeed;

        if (attackStepTimer > 0f)
        {
            attackStepTimer = Mathf.Max(0f, attackStepTimer - Time.fixedDeltaTime);
            targetSpeed = Mathf.Lerp(targetSpeed, attackStepSpeedX, 0.72f);
        }

        float rate = Mathf.Abs(targetSpeed) > 0.01f
            ? acceleration
            : deceleration;

        float newSpeed = Mathf.MoveTowards(
            rb.linearVelocity.x,
            targetSpeed,
            rate * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector2(
            newSpeed,
            rb.linearVelocity.y
        );

        coyoteCounter -= Time.fixedDeltaTime;

        if (isGrounded)
            coyoteCounter = coyoteTime;

        bool jumpedThisStep = false;
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            NatureVfxFactory.SpawnDustPuff(GetFootPosition(), count: 6, upwardBias: 0.35f);

            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            isGrounded = false;
            jumpedThisStep = true;
        }

        if (!jumpedThisStep)
            ApplyVerticalPhysics();
        else
            rb.gravityScale = baseGravityScale;

        previousVelocityY = rb.linearVelocity.y;
    }

    private void ApplyVerticalPhysics()
    {
        float vy = rb.linearVelocity.y;

        if (!isGrounded && Mathf.Abs(vy) < apexVelocityThreshold)
        {
            rb.gravityScale = baseGravityScale * apexGravityMultiplier;
        }
        else if (vy < 0f)
        {
            rb.gravityScale = baseGravityScale * fallGravityMultiplier;
        }
        else
        {
            rb.gravityScale = baseGravityScale;
        }

        if (!jumpHeld && vy > 0f && knockbackTimer <= 0f)
        {
            vy *= (1f - jumpCutMultiplier * Time.fixedDeltaTime);
        }

        if (vy < -maxFallSpeed)
            vy = -maxFallSpeed;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, vy);
    }

    private bool CheckGrounded()
    {
        if (bodyCollider == null)
            return false;

        GetGroundCheckBox(out Vector2 boxCenter, out Vector2 boxSize);

        ContactFilter2D filter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = groundLayers,
            useTriggers = false
        };

        int hitCount = Physics2D.OverlapBox(boxCenter, boxSize, 0f, filter, groundHits);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hit = groundHits[i];
            if (hit == null)
                continue;

            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                continue;

            PlatformEffector2D effector = hit.GetComponent<PlatformEffector2D>();
            if (effector != null && effector.useOneWay)
            {
                if (rb != null && rb.linearVelocity.y > 0.35f)
                    continue;

                if (bodyCollider.bounds.min.y < hit.bounds.max.y - 0.14f)
                    continue;
            }

            return true;
        }

        return false;
    }

    private void GetGroundCheckBox(out Vector2 center, out Vector2 size)
    {
        Bounds bounds = bodyCollider.bounds;
        float width = Mathf.Max(0.10f, bounds.size.x - groundCheckWidthInset);
        center = new Vector2(bounds.center.x, bounds.min.y - groundCheckDistance * 0.25f);
        size = new Vector2(width, groundCheckDistance);
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D col = bodyCollider != null ? bodyCollider : GetComponent<Collider2D>();
        if (col == null)
            return;

        Bounds bounds = col.bounds;
        float width = Mathf.Max(0.10f, bounds.size.x - groundCheckWidthInset);
        Vector2 center = new Vector2(bounds.center.x, bounds.min.y - groundCheckDistance * 0.25f);
        Vector2 size = new Vector2(width, groundCheckDistance);

        Gizmos.color = isGrounded ? Color.green : Color.yellow;
        Gizmos.DrawWireCube(center, size);
    }
}
