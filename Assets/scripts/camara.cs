using UnityEngine;

public class camara : MonoBehaviour
{
    public Transform jugador;

    [Header("Punto muerto")]
    public float limiteIzquierda = 2f;
    public float limiteDerecha = 2f;

    [Header("Limite de cámara")]
    public float limiteMinX = -10f;
    public float limiteMaxX = 10f;

    float alturaFija;

    void Start()
    {
        alturaFija = transform.position.y;
    }

    void LateUpdate()
    {
        if (!jugador)
            return;

        Vector3 posicion = transform.position;

        float distanciaX = jugador.position.x - transform.position.x;

        if (distanciaX > limiteDerecha)
        {
            posicion.x = jugador.position.x - limiteDerecha;
        }
        else if (distanciaX < -limiteIzquierda)
        {
            posicion.x = jugador.position.x + limiteIzquierda;
        }

        posicion.x = Mathf.Clamp(
            posicion.x,
            limiteMinX,
            limiteMaxX
        );

        posicion.y = alturaFija;

        transform.position = posicion;
    }
}