using UnityEngine;

public class Enemigo : MonoBehaviour
{
    [Header("Componentes")]
    public Animator anim;
    public Rigidbody2D rb;
    [Header("Sprite")]
    public SpriteRenderer spriteRenderer;
    [Header("Jugador")]
    public Transform jugador;
    public float radioDeteccion = 8f;
    public float distanciaAtaque = 1.5f;
    public float velocidad = 3f;

    [Header("Rodear jugador")]
    public float velocidadRodear = 1f;

    [Header("Limites de altura")]
    public float limiteArriba = 3f;
    public float limiteAbajo = -3f;

    [Header("Drops aleatorios")]
    public GameObject[] objetosDrop;
    public int cantidadDrop = 1;
    [Range(0, 100)]
    public float probabilidadDrop = 100f;
    public Transform puntoDrop;

    [Header("Hitbox ataque")]
    public Collider2D armaCollider;

    [Header("Ataque")]
    public float tiempoEntreAtaques = 1.5f;
    public float tiempoAnimAtaque = 0.8f;

    [Header("Daño recibido")]
    public float tiempoAnimDaño = 0.3f;

    [Header("Muerte")]
    public float tiempoAnimMuerte = 1f;

    [Header("Tiempo extra")]
    public float tiempoExtra = 0.2f;

    float timerAtaque;
    float timerAnim;
    float timerBloqueo;
    float timerMuerte;

    [Header("Vida")]
    public int vidaMax = 5;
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
        if (!anim)
            anim = GetComponent<Animator>();

        if (!rb)
            rb = GetComponent<Rigidbody2D>();

        vida = vidaMax;
        escalaOriginal = transform.localScale;

        if (armaCollider)
            armaCollider.enabled = false;

        if (!jugador)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");

            if (p)
                jugador = p.transform;
        }

        if (GestionarEnemigos.instancia)
            GestionarEnemigos.instancia.Registrar(this);
    }


    void OnDestroy()
    {
        if (GestionarEnemigos.instancia)
            GestionarEnemigos.instancia.Eliminar(this);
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
                timerBloqueo = tiempoExtra;

                if (GestionarEnemigos.instancia)
                    GestionarEnemigos.instancia.SiguienteTurno();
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

        LimitarAltura();

        ActualizarAnimaciones();
    }


    void IA()
    {
        if (!jugador)
            return;

        float distancia = Vector2.Distance(
            transform.position,
            jugador.position
        );


        if (distancia > radioDeteccion)
        {
            caminar = false;
            rb.velocity = Vector2.zero;
            return;
        }


        Vector2 direccion =
            (jugador.position - transform.position).normalized;


        if (distancia <= distanciaAtaque)
        {
            rb.velocity = Vector2.zero;
            caminar = false;


            if (GestionarEnemigos.instancia.PuedeAtacar(this))
            {
                if (timerAtaque <= 0)
                {
                    MirarJugador();

                    atacar = true;
                    timerAnim = tiempoAnimAtaque;
                    timerAtaque = tiempoEntreAtaques;
                }
            }

            return;
        }


        if (GestionarEnemigos.instancia.PuedeAtacar(this))
        {
            rb.velocity = direccion * velocidad;
        }
        else
        {
            Vector2 rodear = new Vector2(
                -direccion.y,
                direccion.x
            );

            rb.velocity = rodear * velocidadRodear;
        }


        caminar = rb.velocity != Vector2.zero;


        if (direccion.x != 0)
            MirarDireccion(direccion.x);
    }


    void LimitarAltura()
    {
        Vector3 posicion = transform.position;

        posicion.y = Mathf.Clamp(
            posicion.y,
            limiteAbajo,
            limiteArriba
        );

        transform.position = posicion;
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

        escala.x =
            Mathf.Abs(escalaOriginal.x) *
            (direccion > 0 ? -1 : 1);

        transform.localScale = escala;
    }


    void ActualizarAnimaciones()
    {
        anim.SetBool("caminar", caminar);
        anim.SetBool("atacar", atacar);
        anim.SetBool("daño", dañado);
        anim.SetBool("muerto", muerto);
    }


    public void RecibirDaño(int daño)
    {
        if (muerto || invulnerableTimer > 0)
            return;

        vida -= daño;

        invulnerableTimer = tiempoInvulnerable;

        atacar = false;
        caminar = false;

        rb.velocity = Vector2.zero;


        if (vida <= 0)
        {
            vida = 0;
            muerto = true;
            timerMuerte = tiempoAnimMuerte;

            SpawnearDrop();
        }
        else
        {
            dañado = true;
            timerAnim = tiempoAnimDaño;
        }
    }


    void SpawnearDrop()
    {
        if (objetosDrop == null || objetosDrop.Length == 0)
            return;


        if (Random.Range(0f, 100f) > probabilidadDrop)
            return;


        Vector3 posicion = transform.position;


        if (puntoDrop)
            posicion = puntoDrop.position;


        for (int i = 0; i < cantidadDrop; i++)
        {
            int indice = Random.Range(
                0,
                objetosDrop.Length
            );

            Instantiate(
                objetosDrop[indice],
                posicion,
                Quaternion.identity
            );
        }
    }


    public int ObtenerDaño()
    {
        return 1;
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


    void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("arma"))
            return;


        Controles jugadorScript =
            col.GetComponentInParent<Controles>();


        if (jugadorScript)
            RecibirDaño(jugadorScript.ObtenerDaño());
        else
            RecibirDaño(1);
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            radioDeteccion
        );


        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            distanciaAtaque
        );
    }
}