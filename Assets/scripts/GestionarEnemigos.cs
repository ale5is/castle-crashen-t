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

    public void Registrar(Enemigo enemigo)
    {
        if (!enemigos.Contains(enemigo))
        {
            enemigos.Add(enemigo);
        }
    }

    public void Eliminar(Enemigo enemigo)
    {
        int posicion = enemigos.IndexOf(enemigo);

        enemigos.Remove(enemigo);

        if (posicion != -1 && posicion <= turnoActual)
        {
            turnoActual--;
        }

        if (turnoActual < 0)
            turnoActual = 0;

        if (turnoActual >= enemigos.Count)
            turnoActual = 0;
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
    }

    void LimpiarMuertos()
    {
        enemigos.RemoveAll(e => e == null || e.muerto);

        if (turnoActual >= enemigos.Count)
            turnoActual = 0;
    }
}