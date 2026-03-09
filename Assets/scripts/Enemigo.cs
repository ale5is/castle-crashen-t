using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Enemigo : MonoBehaviour
{
    [Header("Refs")]
    public Rigidbody2D rb;
    public Animator anim;
    public Transform player;

    [Header("UI Vida")]
    public Slider vidaSlider;

    [Header("Hitbox ataque")]
    public Collider2D armaCollider;

    [Header("Stats")]
    public float moveSpeed = 3f;
    public float attackDistance = 1.2f;
    public float followDistance = 8f;
    public float stopDeadzone = 0.05f;

    [Header("Attack")]
    public float attackCooldown = 1.5f;
    public float attackHeightTolerance = 0.3f;

    [Header("Vida")]
    public int vidaMax = 5;
    public int vida;

    [Header("Daño")]
    public float invulnerableTime = 0.5f;

    [Header("Escena al morir")]
    public string escenaACargar = "final";

    float invulnerableTimer;
    float attackTimer;

    float inputX;
    float inputY;

    public bool atacar;
    bool caminar;
    bool dañado;
    public bool muerto;

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!anim) anim = GetComponent<Animator>();

        vida = vidaMax;

        if (armaCollider)
            armaCollider.enabled = false;

        // configurar slider
        if (vidaSlider)
        {
            vidaSlider.maxValue = vidaMax;
            vidaSlider.value = vida;
        }
    }

    void Update()
    {
        if (!player || muerto) { anim.SetBool("muerto", muerto); }

        attackTimer -= Time.deltaTime;
        invulnerableTimer -= Time.deltaTime;

        AIBehaviour();
        Animate();
        
    }

    void FixedUpdate()
    {
        Move();
    }

    void AIBehaviour()
    {
        if (atacar || dañado) return;

        Vector2 dir = player.position - transform.position;
        float distance = dir.magnitude;

        float heightDiff = player.position.y - transform.position.y;

        if (distance <= stopDeadzone)
        {
            inputX = 0;
            inputY = 0;
            return;
        }

        dir.Normalize();

        // ATAQUE
        if (distance <= attackDistance && Mathf.Abs(heightDiff) <= attackHeightTolerance)
        {
            inputX = 0;
            inputY = 0;

            if (attackTimer <= 0)
            {
                atacar = true;
                attackTimer = attackCooldown;
            }

            return;
        }

        // SEGUIR
        if (distance <= followDistance)
        {
            if (Mathf.Abs(heightDiff) > attackHeightTolerance)
            {
                inputX = 0;
                inputY = Mathf.Sign(heightDiff);
            }
            else
            {
                inputY = 0;
                inputX = Mathf.Sign(player.position.x - transform.position.x);
            }

            if (inputX != 0)
            {
                float scaleX = inputX > 0 ? -0.5f : 0.5f;
                transform.localScale = new Vector3(scaleX, 0.5f, 0.5f);
            }
        }
        else
        {
            inputX = 0;
            inputY = 0;
        }
    }

    void Move()
    {
        if (atacar || dañado || muerto)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        rb.velocity = new Vector2(inputX, inputY) * moveSpeed;
    }

    void Animate()
    {
        caminar = Mathf.Abs(inputX) > 0.01f || Mathf.Abs(inputY) > 0.01f;

        anim.SetBool("caminar", caminar);
        anim.SetBool("atacar", atacar);
        anim.SetBool("daño", dañado);
        
    }

    // =========================
    // RECIBIR DAÑO
    // =========================

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("arma") && invulnerableTimer <= 0)
        {
            RecibirDaño(1);
        }
    }

    void RecibirDaño(int daño)
    {
        vida -= daño;

        // actualizar slider
        if (vidaSlider)
            vidaSlider.value = vida;

        atacar = false;

        inputX = 0;
        inputY = 0;

        dañado = true;
        invulnerableTimer = invulnerableTime;

        attackTimer = 0;

        if (vida <= 0)
        {
            dañado = true;
            muerto = true;
        }
    }

    // =========================
    // EVENTOS DE ANIMACION
    // =========================

    public void FinDaño()
    {
        dañado = false;
    }

    public void offAttack()
    {
        atacar = false;
        DisableHitbox();
    }

    // =========================
    // HITBOX ATAQUE
    // =========================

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

    // =========================
    // MUERTE
    // =========================

    public void Morir()
    {
        SceneManager.LoadScene(escenaACargar);
    }
}