using UnityEngine;

public class Player : MonoBehaviour
{

    private Rigidbody2D rb2d;
    [SerializeField] private LayerMask groundMask; // LayerMask para identificar o chão

    private float moveInput;
    public float moveSpeed;

    public float jumpForce;
    [SerializeField] private bool onGround;
    private bool wasOnGround;
    private bool isJump;

    // ground circle collider --------------
    private Collider2D[] colliders_1, colliders_2;
    private float groundCheckRadius = 0.036f;  // Tamanho do circulo de colisão para verificar se o player está no chão
    public Transform[] groundCheck;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        InputSystem();
        checkGround();
    }

    private void FixedUpdate()
    {

        Move();
        checkGround();
    }

    // método de movimento do Player
    private void Move()
    {
        rb2d.linearVelocity = new Vector2(moveInput * moveSpeed, rb2d.linearVelocity.y); // moveInput * moveSpeed calcula a velocidade horizontal do Player com base no input e na velocidade de movimento, enquanto rb2d.linearVelocity.y mantém a velocidade vertical atual do Player.
    }

    private void InputSystem()
    {
        moveInput = Input.GetAxisRaw("Horizontal"); // Input.GetAxisRaw("Horizontal") retorna um valor entre -1 e 1, dependendo da direção do input (esquerda ou direita)

        // Virar o Player para a direção do movimento
        if (moveInput != 0f)
        {
            transform.localScale = new Vector3(moveInput, 1f, 1f); // Virar o player 
        }
         if (Input.GetButtonDown("Jump") && onGround)
        {
            Jump();
        }

    }

    void checkGround()
    {
        colliders_1 = Physics2D.OverlapCircleAll(groundCheck[0].position, groundCheckRadius, groundMask); // Verifica se o player está no chão usando um círculo de colisão
        colliders_2 = Physics2D.OverlapCircleAll(groundCheck[1].position, groundCheckRadius, groundMask);

        if (colliders_1.Length > 0 || colliders_2.Length > 0)
        {
            onGround = true;
        }
        else
        {
            onGround = false;
        }
    }
    private void Jump()
    {


        rb2d.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse); // Aplica uma força de impulso para fazer o player pular

    }
}
