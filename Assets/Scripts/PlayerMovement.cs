using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 6f;
    public float jumpforce = 12f;

    public Transform groundCheck;
    public LayerMask groundLayer;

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
        transform.localScale = new Vector3(2, 2, 2);
        else if (moveInput < 0) 
        transform.localScale = new Vector3(-2, 2, 2);

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);

        }
        animator.SetBool("isJumping", !isGrounded);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * velocidad, rb.linearVelocity.y);
        
    }
}

  