using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Detección de suelo")]
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("System")]

    [SerializeField] GameManager gameManager;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private float moveDir = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Verificar si está en el suelo
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        // Detectar toque en pantalla para salto
        if (isGrounded && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Jump();
        }

        // Animación de correr
        bool isRunning = Mathf.Abs(moveDir) > 0.1f;
        anim.SetBool("IsRunning", isRunning);

        // Voltear sprite según dirección
        if (isRunning)
        {
            if (moveDir > 0)
                transform.localScale = new Vector3(1, 1, 1);
            else if (moveDir < 0)
                transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    void FixedUpdate()
    {
        // Aplicar movimiento
        rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
    }

    public void MoveLeft()
    {
        moveDir = -1f;
    }

    public void MoveRight()
    {
        moveDir = 1f;
    }

    public void StopMove()
    {
        moveDir = 0f;
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Meteor"))
        {
            GameManager.Instance.PlayerDied();
        }
    }

}
