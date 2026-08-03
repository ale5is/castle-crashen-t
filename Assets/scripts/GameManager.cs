using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    public Controles jugador;

    [Header("Datos")]
    public int nivel;
    public int experiencia;

    public int vidaMax;
    public int vida;

    public int manaMax;
    public int mana;

    public int pocionesVida;
    public int pocionesMana;

    public int dañoBase;

    bool datosGuardados = false;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += AlCambiarEscena;
    }

    void OnDestroy()
    {
        if (instancia == this)
            SceneManager.sceneLoaded -= AlCambiarEscena;
    }

    void AlCambiarEscena(Scene escena, LoadSceneMode modo)
    {
        BuscarJugador();

        if (jugador != null && datosGuardados)
            CargarDatos();
    }

    void BuscarJugador()
    {
        jugador = FindFirstObjectByType<Controles>();
    }

    public void GuardarDatos()
    {
        BuscarJugador();

        if (jugador == null)
            return;

        nivel = jugador.nivel;
        experiencia = jugador.experiencia;

        vidaMax = jugador.vidaMax;
        vida = jugador.vida;

        manaMax = jugador.manaMax;
        mana = jugador.mana;

        pocionesVida = jugador.pocionesVida;
        pocionesMana = jugador.pocionesMana;

        dañoBase = jugador.dañoBase;

        datosGuardados = true;
    }

    public void CargarDatos()
    {
        if (jugador == null)
            return;

        jugador.nivel = nivel;
        jugador.experiencia = experiencia;

        jugador.vidaMax = vidaMax;
        jugador.vida = vida;

        jugador.manaMax = manaMax;
        jugador.mana = mana;

        jugador.pocionesVida = pocionesVida;
        jugador.pocionesMana = pocionesMana;

        jugador.dañoBase = dañoBase;

        jugador.SendMessage("ActualizarUI", SendMessageOptions.DontRequireReceiver);
    }
}