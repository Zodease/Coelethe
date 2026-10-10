using UnityEngine;

public class PlayerMovement : MonoBehaviour
{


    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float deceleration = 60f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float fallGravityMultiplier = 2f;
    [SerializeField] private float jumpCutMultiplier = 2f;
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private float moveInput;
    private float coyoteCounter;
    private float jumpBufferCounter;

    private bool isGrounded;
    private bool jumpHeld;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        Transform visual = transform.Find("Visual");

        if (visual != null)
        {
            spriteRenderer = visual.GetComponent<SpriteRenderer>();
            animator = visual.GetComponent<Animator>();
        }

        if (spriteRenderer == null)
            Debug.LogError("PlayerMovement: Visual üzerinde SpriteRenderer bulunamadý!", this);

        if (animator == null)
            Debug.LogError("PlayerMovement: Visual üzerinde Animator bulunamadý!", this);
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        if (animator != null)
        {
            animator.SetInteger("AnimState", Mathf.Abs(moveInput) > 0.01f ? 2 : 0);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (moveInput != 0 && spriteRenderer != null)
        {
            spriteRenderer.flipX = moveInput > 0;
        }
    }

    private void FixedUpdate()
    {
        // Horizontal movement
        float targetSpeed = moveInput * moveSpeed;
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

        // Brief grace period after leaving a platform
        coyoteCounter -= Time.fixedDeltaTime;

        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
        }

        // Buffered jump
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            isGrounded = false;
        }

        // Stronger gravity while falling
        if (rb.linearVelocity.y < 0f)
        {
            rb.gravityScale = 3f * fallGravityMultiplier;
        }
        else
        {
            rb.gravityScale = 3f;
        }

        // Releasing jump early shortens the jump
        if (!jumpHeld && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                rb.linearVelocity.y * (1f - jumpCutMultiplier * Time.fixedDeltaTime)
            );
        }

        isGrounded = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }
}

