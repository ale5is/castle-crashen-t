using UnityEngine;
using UnityEngine.SceneManagement;

public class puerta : MonoBehaviour
{
    public string nombreEscena;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Player"))
            return;

        if (GameManager.instancia)
            GameManager.instancia.GuardarDatos();

        SceneManager.LoadScene(nombreEscena);
    }
}