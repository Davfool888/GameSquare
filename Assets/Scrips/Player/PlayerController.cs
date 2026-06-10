using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;

public class PlayerController : NetworkBehaviour
{
    Rigidbody2D rb;

    [Header("Movement")]
    public float moveSpeed = 10f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;

    [Header("Joystick")]
    public JoystickController joystick;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // busca el joystick de la escena
        joystick = FindFirstObjectByType<JoystickController>();

        // activa el acelerometro del celular
        if (Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }
        else
        {

        }
    }

    void Update()
    {
        // solo controla su propio jugador
        if (!isLocalPlayer)
            return;

        RotatePlayer();
        HandleShoot();
    }

    void RotatePlayer()
    {
        if (joystick == null)
            return;

        Vector2 direction = joystick.InputDirection;

        // evita giros cuando esta centrado
        if (direction.magnitude < 0.1f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void FixedUpdate()
    {
        // solo mueve su propio jugador
        if (!isLocalPlayer)
            return;

        if (rb == null)
            return;

        if (Accelerometer.current == null)
            return;

        Vector3 accel = Accelerometer.current.acceleration.ReadValue();

        // movimiento usando la inclinacion del celular
        rb.linearVelocity = new Vector2(
            accel.x * moveSpeed,
            accel.y * moveSpeed
        );
    }

    void HandleShoot()
    {
        bool pressed = false;

        // disparo con mouse para pruebas
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();

            // solo acepta clicks del lado derecho
            if (mousePos.x > Screen.width / 2)
                pressed = true;
        }

        // disparo en celular
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPos =
                Touchscreen.current.primaryTouch.position.ReadValue();

            // solo acepta toques del lado derecho
            if (touchPos.x > Screen.width / 2)
                pressed = true;
        }

        if (pressed)
            Shoot();
    }

    public void Shoot()
    {
        if (bulletPrefab == null)
        {
            return;
        }

        GameObject bullet = Instantiate(
            bulletPrefab,
            transform.position,
            Quaternion.identity
        );

        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();

        if (rbBullet == null)
            return;

        // la bala sale hacia donde apunta el jugador
        Vector2 direction = transform.up;

        rbBullet.linearVelocity = direction * bulletSpeed;
    }
}