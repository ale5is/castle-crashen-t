using UnityEngine;
using UnityEngine.UI;

public class Controles : MonoBehaviour
{
    [Header("Refs")]
    public Rigidbody2D rb;
    public Animator anim;

    [Header("UI")]
    public Slider vidaSlider;

    [Header("Canvas Muerte")]
    public GameObject canvasMuerte;

    [Header("Hitbox arma")]
    public Collider2D armaCollider;

    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Limites de movimiento")]
    public float limiteIzquierda = -10f;
    public float limiteDerecha = 10f;
    public float limiteAbajo = -3f;
    public float limiteArriba = 3f;

    [Header("Vida")]
    public int vida = 5;
    public float invulnerableTime = 1.5f;

    [Header("Carril (profundidad)")]
    public float minY = -2f;
    public float maxY = 2f;

    float inputX;
    float inputY;

    float invulTimer;

    public bool suelo;
    public bool caminar;
    public bool atacar;
    public bool saltar;
    public bool dañado;

    public Collider2D Psalto;

    void Awake()
    {
        if (!rb)
            rb = GetComponent<Rigidbody2D>();

        if (!anim)
            anim = GetComponent<Animator>();

        if (armaCollider)
            armaCollider.enabled = false;

        if (vidaSlider)
        {
            vidaSlider.maxValue = vida;
            vidaSlider.value = vida;
        }

        if (canvasMuerte)
            canvasMuerte.SetActive(false);
    }

    void Update()
    {
        invulTimer -= Time.deltaTime;

        if (!dañado)
        {
            InputMove();
            InputJump();
            InputAttack();
        }

        Animate();
    }

    void FixedUpdate()
    {
        Move();
    }

    void InputMove()
    {
        inputX = Input.GetAxisRaw("Horizontal");
        inputY = Input.GetAxisRaw("Vertical");

        if (inputX != 0)
        {
            transform.localScale =
                new Vector3(inputX > 0 ? -1 : 1, 1, 1);
        }
    }

    void InputJump()
    {
        if (Input.GetKey(KeyCode.Space) && suelo)
            Jump();
    }

    void InputAttack()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && !atacar)
            atacar = true;
    }

    void Move()
    {
        if (dañado)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        Vector2 movimiento;

        if (saltar)
        {
            movimiento = new Vector2(
                inputX * moveSpeed,
                rb.velocity.y
            );
        }
        else
        {
            movimiento = new Vector2(
                inputX * moveSpeed,
                inputY * moveSpeed
            );
        }

        rb.velocity = movimiento;


        Vector3 posicion = transform.position;

        posicion.x = Mathf.Clamp(
            posicion.x,
            limiteIzquierda,
            limiteDerecha
        );

        posicion.y = Mathf.Clamp(
            posicion.y,
            limiteAbajo,
            limiteArriba
        );

        transform.position = posicion;
    }

    void Jump()
    {
        suelo = false;
        saltar = true;

        Psalto.isTrigger = false;
        rb.gravityScale = 2;

        rb.velocity = new Vector2(
            rb.velocity.x,
            0
        );

        rb.AddForce(
            Vector2.up * jumpForce,
            ForceMode2D.Impulse
        );
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("enemigo"))
        {
            RecibirDaño(1);
        }
    }

    public void RecibirDaño(int daño)
    {
        if (invulTimer > 0)
            return;

        vida -= daño;

        invulTimer = invulnerableTime;

        dañado = true;

        if (vidaSlider)
            vidaSlider.value = vida;

        Invoke(nameof(FinDaño), 1f);

        if (vida <= 0)
            Morir();
    }

    void Morir()
    {
        Debug.Log("Jugador muerto");

        if (canvasMuerte)
            canvasMuerte.SetActive(true);

        rb.velocity = Vector2.zero;

        this.enabled = false;
    }

    public void FinDaño()
    {
        dañado = false;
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

    void Animate()
    {
        caminar =
            Mathf.Abs(inputX) > 0 ||
            Mathf.Abs(inputY) > 0;

        anim.SetBool("caminar", caminar);
        anim.SetBool("atacar", atacar);
        anim.SetBool("saltar", saltar);
        anim.SetBool("dañado", dañado);
    }

    public void offAttack()
    {
        atacar = false;
        DisableHitbox();
    }

    public void EnableHitbox()
    {
        if (armaCollider)
            armaCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        if (armaCollider)
            armaCollider.enabled = false;
    }
}