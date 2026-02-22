using UnityEngine;

public class suelo : MonoBehaviour
{
    public Transform player;
    public float offsetY = -1f;

    Controles ctrl;

    void Start()
    {
        if (player)
            ctrl = player.GetComponent<Controles>();
    }

    void LateUpdate()
    {
        if (!player || !ctrl) return;

        Vector3 pos = transform.position;
        pos.x = player.position.x;

        if (!ctrl.saltar)
        {
            pos.y = player.position.y + offsetY;
        }

        transform.position = pos;
    }
}