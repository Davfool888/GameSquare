using UnityEngine;
using UnityEngine.EventSystems;

public class ShootButton : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        // busca el player en escena
        PlayerController player =
            FindFirstObjectByType<PlayerController>();

        if (player != null)
        {
            // dispara si existe el player
            player.Shoot();
        }
    }
}