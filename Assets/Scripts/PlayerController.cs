using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 6f;
    public float runSpeed = 10f;
    public float jumpForce = 13f;

    [Header("Escalada")]
    public float climbSpeed = 5f;
    public LayerMask climbableLayer;
    public Transform climbCheck;
    public float climbCheckRadius = 0.25f;

    [Header("Deteccao de Chao")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip jumpClip;

    private Rigidbody2D rb;
    private Animator anim;
    private float moveX;
    private float moveY;
    private bool isGrounded;
    private bool isClimbing;
    private float defaultGravity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        defaultGravity = rb.gravityScale;
    }

    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        bool nearClimbable = false;
        if (climbCheck != null)
        {
            nearClimbable = Physics2D.OverlapCircle(climbCheck.position, climbCheckRadius, climbableLayer);
        }

        if (nearClimbable && Mathf.Abs(moveY) > 0.1f)
        {
            isClimbing = true;
        }
        else if (!nearClimbable)
        {
            isClimbing = false;
        }

        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(moveX * walkSpeed * 0.6f, moveY * climbSpeed);
        }
        else
        {
            rb.gravityScale = defaultGravity;
            bool isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            float currentSpeed = isRunning ? runSpeed : walkSpeed;
            rb.linearVelocity = new Vector2(moveX * currentSpeed, rb.linearVelocity.y);

            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                if (sfxSource != null && jumpClip != null)
                {
                    sfxSource.PlayOneShot(jumpClip);
                }
            }
        }

        if (moveX > 0.01f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (moveX < -0.01f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }

        bool runningActive = !isClimbing && Mathf.Abs(moveX) > 0.1f && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        anim.SetFloat("Speed", Mathf.Abs(moveX));
        anim.SetBool("IsRunning", runningActive);
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetBool("IsClimbing", isClimbing);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        if (climbCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(climbCheck.position, climbCheckRadius);
        }
    }
}
