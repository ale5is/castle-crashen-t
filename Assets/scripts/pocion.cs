using UnityEngine;

public class PickupPocion : MonoBehaviour
{
    public enum Tipo
    {
        Vida,
        Mana
    }

    public Tipo tipo = Tipo.Vida;

    [Header("Cantidad")]
    public int cantidad = 1;


    void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Player"))
            return;


        Controles jugador = col.GetComponent<Controles>();

        if (jugador == null)
            return;


        if (tipo == Tipo.Vida)
        {
            jugador.pocionesVida++;
            Debug.Log("Pociones vida +" + cantidad);
        }
        else
        {
            jugador.pocionesMana++;
            Debug.Log("Pociones mana +" + cantidad);
        }


        Destroy(gameObject);
    }
}