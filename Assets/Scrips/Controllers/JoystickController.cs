using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickController : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;

    // direccion del input normalizada
    public Vector2 InputDirection { get; private set; }

    float radius;

    private void Start()
    {
        // calcula el radio del joystick
        radius = background.sizeDelta.x / 2f;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out position
        );

        // limita el movimiento dentro del circulo
        position = Vector2.ClampMagnitude(position, radius);

        handle.anchoredPosition = position;

        // normaliza el input para usarlo en movimiento
        InputDirection = position / radius;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // resetea el joystick al soltar
        handle.anchoredPosition = Vector2.zero;
        InputDirection = Vector2.zero;
    }
}