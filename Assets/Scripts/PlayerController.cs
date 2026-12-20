using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    [SerializeField] private bool isGrounded;

    [Header("Animation & Scene")]
    public Animator animator;
    public string speedParameterName = "Speed";
    public string clearSceneName = "ClearScene";

    private Rigidbody2D rb;
    private float moveInput;
    private bool jumpPressed;
    private bool touchGroundFallback;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void Update()
    {
        moveInput = 0f;
        jumpPressed = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveInput -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveInput += 1f;
            if (Keyboard.current.spaceKey.wasPressedThisFrame ||
                Keyboard.current.wKey.wasPressedThisFrame ||
                Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                jumpPressed = true;
            }
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        float legacyH = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(legacyH) > 0.01f) moveInput = legacyH;
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            jumpPressed = true;
        }
#endif

        // 翻轉面向（貓咪預設朝右）
        if (moveInput > 0.01f)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (moveInput < -0.01f)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }

        // 執行跳躍
        if (jumpPressed && (isGrounded || touchGroundFallback))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            touchGroundFallback = false;
            Debug.Log("JUMP!");
        }

        // 更新 Animator Speed
        if (animator != null)
        {
            animator.SetFloat(speedParameterName, Mathf.Abs(moveInput));
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        bool circleHit = false;
        if (groundCheck != null)
        {
            circleHit = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        isGrounded = circleHit || touchGroundFallback;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayer) != 0 || collision.gameObject.name.Contains("Cloud"))
        {
            touchGroundFallback = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        touchGroundFallback = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish") && !string.IsNullOrEmpty(clearSceneName))
        {
            SceneManager.LoadScene(clearSceneName);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}