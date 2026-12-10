using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    public float speed = 3f;
    private bool movingRight = true;
    private Rigidbody2D rb;

    [Header("Detectores")]
    public Transform groundCheck;
    public float distanceToGround = 1.5f;
    public float distanceToWall = 1.5f;
    public LayerMask groundLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Mover con Rigidbody
        rb.linearVelocity = new Vector2(movingRight ? speed : -speed, rb.linearVelocity.y);

        Vector2 direction = movingRight ? Vector2.right : Vector2.left;

        // Revisa si hay suelo adelante
        RaycastHit2D isGroundAhead = Physics2D.Raycast(groundCheck.position, Vector2.down, distanceToGround, groundLayer);

        // Revisa si hay pared adelante
        RaycastHit2D isWallAhead = Physics2D.Raycast(transform.position, direction, distanceToWall, groundLayer);

        // Si no hay suelo o hay pared, se da la vuelta
        if (isGroundAhead.collider == null || isWallAhead.collider != null)
        {
            Flip();
        }
    }

    void Flip()
    {
        movingRight = !movingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(groundCheck.position, Vector2.down * distanceToGround);

            Vector2 direction = movingRight ? Vector2.right : Vector2.left;
            Gizmos.DrawRay(transform.position, direction * distanceToWall);
        }
    }
}