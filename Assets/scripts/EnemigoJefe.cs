using UnityEngine;
using UnityEngine.UI;

public class EnemigoJefe : MonoBehaviour
{
    [Header("Componentes")]
    public Animator anim;
    public Rigidbody2D rb;

    [Header("Vida UI")]
    public Slider vidaSlider;

    [Header("Hitbox ataque")]
    public Collider2D armaCollider;
    public Collider2D armaCollider2;

    [Header("Jugador")]
    public Transform jugador;
    public float radioDeteccion = 8f;
    public float distanciaAtaque = 1.5f;
    public float velocidad = 3f;

    [Header("Ataque")]
    public float tiempoEntreAtaques = 1.5f;
    public float tiempoAnimAtaque = 0.8f;

    bool ataqueActual1;

    [Header("Daño recibido")]
    public float tiempoAnimDaño = 0.3f;

    [Header("Muerte")]
    public float tiempoAnimMuerte = 1f;
    [Header("Al morir")]
    public GameObject objetoActivar;

    [Header("Bloqueo")]
    public float tiempoExtra = 0.2f;

    float timerAtaque;
    float timerAnim;
    float timerBloqueo;
    float timerMuerte;

    [Header("Vida")]
    public int vidaMax = 20;
    public int vida;

    [Header("Estados")]
    public bool caminar;
    public bool atacar;
    public bool dañado;
    public bool muerto;

    [Header("Invulnerabilidad")]
    public float tiempoInvulnerable = 0.5f;

    float invulnerableTimer;

    Vector3 escalaOriginal;

    void Awake()
    {
        if (objetoActivar)
            objetoActivar.SetActive(false);

        if (!anim)
            anim = GetComponent<Animator>();

        if (!rb)
            rb = GetComponent<Rigidbody2D>();

        vida = vidaMax;

        escalaOriginal = transform.localScale;

        if (armaCollider)
            armaCollider.enabled = false;

        if (armaCollider2)
            armaCollider2.enabled = false;

        if (vidaSlider)
        {
            vidaSlider.maxValue = vidaMax;
            vidaSlider.value = vida;
        }

        if (!jugador)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");

            if (p)
                jugador = p.transform;
        }
    }

    void Update()
    {
        invulnerableTimer -= Time.deltaTime;

        if (timerAtaque > 0)
            timerAtaque -= Time.deltaTime;

        if (muerto)
        {
            timerMuerte -= Time.deltaTime;
            rb.velocity = Vector2.zero;
            ActualizarAnimaciones();

            if (timerMuerte <= 0)
                Destroy(gameObject);

            return;
        }

        if (timerAnim > 0)
        {
            timerAnim -= Time.deltaTime;

            if (timerAnim <= 0)
            {
                atacar = false;
                dañado = false;
                DisableHitbox();
                timerBloqueo = tiempoExtra;
            }
        }

        if (timerBloqueo > 0)
        {
            timerBloqueo -= Time.deltaTime;
            caminar = false;
            rb.velocity = Vector2.zero;
            ActualizarAnimaciones();
            return;
        }

        if (!atacar && !dañado)
            IA();

        ActualizarAnimaciones();
    }

    void IA()
    {
        if (!jugador)
            return;

        float distancia = Vector2.Distance(transform.position, jugador.position);

        if (distancia > radioDeteccion)
        {
            caminar = false;
            rb.velocity = Vector2.zero;
            return;
        }

        if (distancia <= distanciaAtaque)
        {
            caminar = false;
            rb.velocity = Vector2.zero;

            if (timerAtaque <= 0)
            {
                MirarJugador();
                ElegirAtaque();

                atacar = true;

                timerAnim = tiempoAnimAtaque;
                timerAtaque = tiempoEntreAtaques;
            }

            return;
        }

        Vector2 direccion = (jugador.position - transform.position).normalized;

        rb.velocity = direccion * velocidad;

        caminar = true;

        if (direccion.x != 0)
            MirarDireccion(direccion.x);
    }

    void ElegirAtaque()
    {
        ataqueActual1 = Random.Range(0, 2) == 0;
    }

    void ActualizarAnimaciones()
    {
        anim.SetBool("caminar", caminar);
        anim.SetBool("atacar", atacar && ataqueActual1);
        anim.SetBool("atacar2", atacar && !ataqueActual1);
        anim.SetBool("daño", dañado);
        anim.SetBool("muerto", muerto);
    }

    void MirarJugador()
    {
        if (!jugador)
            return;

        float dir = jugador.position.x - transform.position.x;

        if (dir != 0)
            MirarDireccion(dir);
    }

    void MirarDireccion(float direccion)
    {
        Vector3 escala = escalaOriginal;
        escala.x = Mathf.Abs(escalaOriginal.x) * (direccion > 0 ? -1 : 1);
        transform.localScale = escala;
    }

    public void RecibirDaño(int daño)
    {
        if (muerto || invulnerableTimer > 0)
            return;

        vida -= daño;

        if (vidaSlider)
            vidaSlider.value = vida;

        invulnerableTimer = tiempoInvulnerable;

        atacar = false;
        caminar = false;

        rb.velocity = Vector2.zero;

        if (vida <= 0)
        {
            vida = 0;
            muerto = true;
            timerMuerte = tiempoAnimMuerte;
            if (objetoActivar)
                objetoActivar.SetActive(true);

        }
        else
        {
            dañado = true;
            timerAnim = tiempoAnimDaño;
        }
    }

    public void EnableHitbox()
    {
        if (ataqueActual1)
        {
            if (armaCollider)
                armaCollider.enabled = true;
        }
        else
        {
            if (armaCollider2)
                armaCollider2.enabled = true;
        }
    }

    public void DisableHitbox()
    {
        if (armaCollider)
            armaCollider.enabled = false;

        if (armaCollider2)
            armaCollider2.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("arma"))
            return;


        Controles jugadorScript =
            col.GetComponentInParent<Controles>();


        if (jugadorScript == null)
        {
            Debug.LogWarning("No se encontró el script Controles en el arma");
            RecibirDaño(1);
            return;
        }


        int daño = jugadorScript.ObtenerDaño();


        Debug.Log("Enemigo recibió daño: " + daño);


        RecibirDaño(daño);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaAtaque);
    }
}