using Mirror;
using UnityEngine;

public class ScreenBounds2D : MonoBehaviour
{
    public Transform player;

    void LateUpdate()
    {
        // solo funciona si hay conexion activa
        if (!NetworkClient.isConnected)
            return;

        if (player == null)
            return;

        // evita mover el player si esta desactivado
        if (!player.gameObject.activeInHierarchy)
            return;

        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
        Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));

        Vector3 pos = player.position;

        // limita el movimiento dentro de la pantalla
        pos.x = Mathf.Clamp(pos.x, min.x, max.x);
        pos.y = Mathf.Clamp(pos.y, min.y, max.y);

        player.position = pos;
    }
}