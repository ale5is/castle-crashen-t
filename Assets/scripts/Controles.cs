using UnityEngine;

public class Controles : MonoBehaviour
{
    [Header("Refs")]
    public Rigidbody2D rb;
    public Animator anim;

    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Carril (profundidad)")]
    public float minY = -2f;
    public float maxY = 2f;

    float inputX;
    float inputY;

    public bool suelo;
    public bool caminar;
    public bool atacar;
    public bool saltar;
    public Collider2D Psalto;

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!anim) anim = GetComponent<Animator>();
    }

    void Update()
    {
        InputMove();
        InputJump();
        InputAttack();
        
        Animate();
    }

    void FixedUpdate()
    {
        Move();
        ClampLane();
    }

    // =========================
    // INPUT
    // =========================
    void InputMove()
    {
        inputX = Input.GetAxisRaw("Horizontal");
        inputY = Input.GetAxisRaw("Vertical");

        // Flip personaje
        if (inputX != 0)
            transform.localScale = new Vector3(inputX > 0 ? -1 : 1, 1, 1);
    }

    void InputJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && suelo)
            Jump();
    }

    void InputAttack()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && !atacar)
            atacar = true;
    }

    // =========================
    // MOVIMIENTO
    // =========================
    void Move()
    {
        if (saltar)
        {
            // en el aire solo X
            rb.velocity = new Vector2(inputX * moveSpeed, rb.velocity.y);
        }
        else
        {
            // movimiento beat em up (X + Y profundidad)
            rb.velocity = new Vector2(inputX * moveSpeed, inputY * moveSpeed);
        }
    }

    void Jump()
    {
        suelo = false;
        saltar = true;
        Psalto.isTrigger = false;
        rb.gravityScale = 2;
        // reset velocidad vertical
        rb.velocity = new Vector2(rb.velocity.x, 0);

        // impulso
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("Ground"))
        {
            suelo = true;
            saltar = false;
            rb.gravityScale = 0;
            Psalto.isTrigger = true;
        }
    }

    // =========================
    // LIMITAR PROFUNDIDAD
    // =========================
    void ClampLane()
    {
        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }

    // =========================
    // ANIMACIONES
    // =========================
    void Animate()
    {
        caminar = Mathf.Abs(inputX) > 0 || Mathf.Abs(inputY) > 0;

        anim.SetBool("caminar", caminar);
        anim.SetBool("atacar", atacar);
        anim.SetBool("saltar", saltar);
    }

    // Llamar desde Animation Event
    public void offAttack()
    {
        atacar = false;
    }
}