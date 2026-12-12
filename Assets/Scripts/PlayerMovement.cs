using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 6f;
    public float jumpforce = 4f;

    public Transform groundCheck;
    public LayerMask groundLayer;

    public AudioSource audioSource;
    public AudioClip jumpSound;

    private Animator animator;
    private float moveInput;

    private Rigidbody2D rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        

        if (moveInput> 0) 
        transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) 
        transform.localScale = new Vector3(-1, 1, 1);

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);
            audioSource.PlayOneShot(jumpSound);

        }
        animator.SetBool("isJumping", !isGrounded);
        animator.SetBool("isRunning", moveInput != 0);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * velocidad, rb.linearVelocity.y);
        
    }
}

  