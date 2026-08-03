using UnityEngine;
using System.Collections.Generic;

public class GestionarEnemigos : MonoBehaviour
{
    public static GestionarEnemigos instancia;

    public List<Enemigo> enemigos = new List<Enemigo>();

    int turnoActual = 0;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        Enemigo[] lista = FindObjectsByType<Enemigo>(FindObjectsSortMode.None);

        foreach (Enemigo enemigo in lista)
            Registrar(enemigo);
    }

    public void Registrar(Enemigo enemigo)
    {
        if (!enemigo)
            return;

        if (!enemigos.Contains(enemigo))
        {
            enemigos.Add(enemigo);
            ActualizarOrdenSprites();
        }
    }

    public void Eliminar(Enemigo enemigo)
    {
        int posicion = enemigos.IndexOf(enemigo);

        enemigos.Remove(enemigo);

        if (posicion != -1 && posicion <= turnoActual)
            turnoActual--;

        if (turnoActual < 0)
            turnoActual = 0;

        if (turnoActual >= enemigos.Count)
            turnoActual = 0;

        ActualizarOrdenSprites();
    }

    public bool PuedeAtacar(Enemigo enemigo)
    {
        LimpiarMuertos();

        if (enemigos.Count == 0)
            return false;

        if (turnoActual >= enemigos.Count)
            turnoActual = 0;

        return enemigos[turnoActual] == enemigo;
    }

    public void SiguienteTurno()
    {
        LimpiarMuertos();

        if (enemigos.Count == 0)
            return;

        turnoActual++;

        if (turnoActual >= enemigos.Count)
            turnoActual = 0;

        ActualizarOrdenSprites();
    }

    void ActualizarOrdenSprites()
    {
        for (int i = 0; i < enemigos.Count; i++)
        {
            if (enemigos[i] && enemigos[i].spriteRenderer)
            {
                enemigos[i].spriteRenderer.sortingOrder =
                    (i == turnoActual) ? 2 : 1;
            }
        }
    }

    void LimpiarMuertos()
    {
        enemigos.RemoveAll(e => e == null || e.muerto);

        if (turnoActual >= enemigos.Count)
            turnoActual = 0;

        ActualizarOrdenSprites();
    }
}