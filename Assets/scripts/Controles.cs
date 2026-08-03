using UnityEngine;
using UnityEngine.UI;

public class Controles : MonoBehaviour
{
    [Header("Refs")]
    public Rigidbody2D rb;
    public Animator anim;

    [Header("UI")]
    public Slider vidaSlider;
    public Slider manaSlider;

    [Header("Canvas Muerte")]
    public GameObject canvasMuerte;

    [Header("Hitbox arma")]
    public Collider2D armaCollider;

    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Limites")]
    public float limiteIzquierda = -10f;
    public float limiteDerecha = 10f;
    public float limiteAbajo = -3f;
    public float limiteArriba = 3f;

    [Header("Nivel")]
    public int nivel = 1;
    public int experiencia = 0;

    [Header("Vida")]
    public int vidaMax = 100;
    public int vida;

    [Header("Mana")]
    public int manaMax = 100;
    public int mana;

    [Header("Pociones")]
    public int pocionesVida = 3;
    public int pocionesMana = 3;
    public int curacionPocion = 30;
    public int manaPocion = 40;

    [Header("Ataque")]
    public int dañoBase = 10;
    public int dañoExtraMana = 20;
    public int costoManaAtaque = 10;

    int dañoActual;

    [Header("Daño recibido")]
    public float invulnerableTime = 1.5f;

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

        vida = vidaMax;
        mana = manaMax;

        dañoActual = dañoBase;

        if (armaCollider)
            armaCollider.enabled = false;

        ActualizarUI();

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
            InputPociones();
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
        // Ataque normal
        if (Input.GetMouseButtonDown(0) && !atacar)
        {
            dañoActual = dañoBase;
            atacar = true;
        }


        // Ataque con mana
        if (Input.GetMouseButtonDown(1) && !atacar)
        {
            if (mana >= costoManaAtaque)
            {
                mana -= costoManaAtaque;

                dañoActual =
                    dañoBase + dañoExtraMana;

                ActualizarUI();
            }
            else
            {
                dañoActual = dañoBase;
            }

            atacar = true;
        }
    }


    void InputPociones()
    {
        if (Input.GetKeyDown(KeyCode.E))
            UsarPocionVida();


        if (Input.GetKeyDown(KeyCode.Q))
            UsarPocionMana();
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
            movimiento =
                new Vector2(
                    inputX * moveSpeed,
                    rb.velocity.y
                );
        }
        else
        {
            movimiento =
                new Vector2(
                    inputX * moveSpeed,
                    inputY * moveSpeed
                );
        }


        rb.velocity = movimiento;


        Vector3 posicion = transform.position;


        posicion.x =
            Mathf.Clamp(
                posicion.x,
                limiteIzquierda,
                limiteDerecha
            );


        posicion.y =
            Mathf.Clamp(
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

        if (Psalto)
            Psalto.isTrigger = false;


        rb.gravityScale = 2;


        rb.velocity =
            new Vector2(
                rb.velocity.x,
                0
            );


        rb.AddForce(
            Vector2.up * jumpForce,
            ForceMode2D.Impulse
        );
    }


    void UsarPocionVida()
    {
        if (pocionesVida <= 0 || vida >= vidaMax)
            return;


        pocionesVida--;

        vida += curacionPocion;


        if (vida > vidaMax)
            vida = vidaMax;


        ActualizarUI();
    }


    void UsarPocionMana()
    {
        if (pocionesMana <= 0 || mana >= manaMax)
            return;


        pocionesMana--;


        mana += manaPocion;


        if (mana > manaMax)
            mana = manaMax;


        ActualizarUI();
    }


    public int ObtenerDaño()
    {
        return dañoActual;
    }


    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("enemigo"))
            RecibirDaño(10);
    }


    public void RecibirDaño(int daño)
    {
        if (invulTimer > 0)
            return;


        vida -= daño;

        invulTimer = invulnerableTime;

        dañado = true;


        ActualizarUI();


        Invoke(nameof(FinDaño), 1f);


        if (vida <= 0)
            Morir();
    }


    void Morir()
    {
        if (GameManager.instancia)
        {
            GameManager.instancia.nivel = 1;
            GameManager.instancia.experiencia = 0;

            GameManager.instancia.vidaMax = 100;
            GameManager.instancia.vida = 100;

            GameManager.instancia.manaMax = 100;
            GameManager.instancia.mana = 100;

            GameManager.instancia.pocionesVida = 1;
            GameManager.instancia.pocionesMana = 1;

            GameManager.instancia.dañoBase = 10;
        }

        if (canvasMuerte)
            canvasMuerte.SetActive(true);

        rb.velocity = Vector2.zero;
        enabled = false;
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


            if (Psalto)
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

        dañoActual = dañoBase;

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


    void ActualizarUI()
    {
        if (vidaSlider)
        {
            vidaSlider.maxValue = vidaMax;
            vidaSlider.value = vida;
        }


        if (manaSlider)
        {
            manaSlider.maxValue = manaMax;
            manaSlider.value = mana;
        }
    }


    public void SubirNivel()
    {
        nivel++;

        vidaMax += 20;
        manaMax += 20;
        dañoBase += 2;

        vida = vidaMax;
        mana = manaMax;

        ActualizarUI();
    }
}