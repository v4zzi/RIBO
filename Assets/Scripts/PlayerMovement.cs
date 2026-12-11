using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;

    [SerializeField]
    private bool isFacingRight = true;

    [Header("Movimiento Horizontal")]
    [Tooltip("Velocidad de desplazamiento lateral del personaje.")]
    public float moveSpeed = 8f;

    [Header("Configuración de Salto y Gravedad")]
    [Tooltip("Fuerza inicial aplicada hacia arriba al saltar.")]
    public float jumpForce = 12f;
    [Tooltip("Gravedad personalizada aplicada por código en lugar de la nativa de Unity.")]
    public float customGravity = 35f;
    [Tooltip("Multiplicador de gravedad al caer para que el descenso sea más rápido y con peso.")]
    public float fallMultiplier = 2.5f;

    [Header("Coyote Time y Jump Buffer (Sensibilidad de Salto)")]
    [Tooltip("Tiempo de gracia (en segundos) para saltar justo después de salir de una plataforma.")]
    public float coyoteTime = 0.15f;
    private float coyoteTimeCounter;

    [Tooltip("Tiempo de gracia (en segundos) para registrar un salto antes de tocar el suelo.")]
    public float jumpBufferTime = 0.15f;
    private float jumpBufferCounter;

    [Header("Detección de Suelo")]
    [Tooltip("Objeto vacío posicionado en los pies del jugador para comprobar colisión.")]
    public Transform groundCheck;
    [Tooltip("Radio del círculo de detección de suelo.")]
    public float checkRadius = 0.2f;
    [Tooltip("Capa asignada para identificar las superficies del piso.")]
    public LayerMask groundLayer;
    public bool isGrounded;

    private float verticalVelocity;

    void OnEnable()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (anim == null) anim = GetComponent<Animator>();

        rb.gravityScale = 0f;
        verticalVelocity = 0f;
    }

    void OnDisable()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocityY);
        }
    }

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        float horizontalVelocity = moveInput * moveSpeed;

        if (rb.linearVelocityX > 0f && isFacingRight)
        {
            Flip();
        }
        else if (rb.linearVelocityX < 0 && !isFacingRight)
        {
            Flip();
        }

        // Protegido para que no congele al enemigo si no tiene Animator
        if (anim != null)
        {
            AnimatorController();
        }

        // Protegido para que no congele al enemigo si falta groundCheck
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        }
        else
        {
            isGrounded = true;
        }

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (coyoteTimeCounter > 0f && jumpBufferCounter > 0f)
        {
            verticalVelocity = jumpForce;
            coyoteTimeCounter = 0f;
            jumpBufferCounter = 0f;
        }

        if (isGrounded && verticalVelocity <= 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            float currentGravity = customGravity;
            if (verticalVelocity < 0)
            {
                currentGravity *= fallMultiplier;
            }

            verticalVelocity -= currentGravity * Time.deltaTime;
        }

        rb.linearVelocity = new Vector2(horizontalVelocity, verticalVelocity);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.Rotate(0, 180, 0);
    }

    private void AnimatorController()
    {
        bool isMoving = rb.linearVelocityX != 0;
        bool isFalling = verticalVelocity < 0;
        bool isJumping = verticalVelocity > 1;
        anim.SetBool("isMoving", isMoving);
    }
}