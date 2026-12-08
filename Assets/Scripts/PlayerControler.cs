using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // 1. Variables que pide el taller
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    private Rigidbody2D rb;
    private bool isGrounded = false;
    private bool facingRight = true;

    private Animator animator;

    // 2. Al iniciar el juego, buscamos el Rigidbody2D
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // 3. Se ejecuta en cada frame para leer el teclado
    void Update()
    {
        // Movimiento Horizontal: A / D o Flechas
        float moveInput = Input.GetAxis("Horizontal");

        float speedAnimation = Mathf.Abs(moveInput);
        animator.SetFloat("Speed", speedAnimation);

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // Salto: solo si está tocando el suelo
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Voltear a izquierda / derecha
        if (moveInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && facingRight)
        {
            Flip();
        }
    }

    // 4. Cuando TOCA el suelo, permite saltar
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("isJump", false);
        }
    }

    // 5. Cuando SALE del suelo, ya no permite saltar en el aire
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            animator.SetBool("isJump", true);
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}