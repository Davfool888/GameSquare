using System;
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

    public GameObject joystickPrefab;

    float logTimer = 0f;

    void Start()
    {
        Debug.Log("Player iniciado: " + gameObject.name);

        rb = GetComponent<Rigidbody2D>();

        Debug.Log("Posición jugador: " + transform.position);
        Debug.Log("Escala jugador: " + transform.localScale);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            Debug.Log("Sprite encontrado: " + sr.sprite);
            sr.color = Color.red;
        }
        else
        {
            Debug.Log("NO TIENE SPRITE RENDERER");
        }

        transform.localScale = Vector3.one * 3f;

        if (!isLocalPlayer)
            return;


        joystick = FindFirstObjectByType<JoystickController>();

        if (Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }
    }

    private void Update()
    {
        if (!isLocalPlayer)
            return;


        Debug.Log("UPDATE LOCAL PLAYER");

        RotatePlayer();
        HandleShoot();

        logTimer += Time.deltaTime;

        if (logTimer >= 1f)
        {
            logTimer = 0f;

            Debug.Log(
                "Player: " + gameObject.name +
                " | Local: " + isLocalPlayer +
                " | Posicion: " + transform.position
            );
        }

    }

    void RotatePlayer()
    {

        Debug.Log("RotatePlayer ejecutándose");

        if (joystick == null)
        {
            Debug.Log("Joystick es NULL");
            return;
        }

        Vector2 direction = joystick.InputDirection;

        if (direction.magnitude < 0.1f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }


    void FixedUpdate()
    {
        if (!isLocalPlayer)
            return;

        if (Accelerometer.current != null)
        {
            UnityEngine.Vector3 accel = Accelerometer.current.acceleration.ReadValue();

            rb.linearVelocity = new UnityEngine.Vector2(
                accel.x * moveSpeed,
                accel.y * moveSpeed
            );
        }
    }

    void HandleShoot()
    {
        bool pressed = false;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();

            if (mousePos.x > Screen.width / 2)
            {
                pressed = true;

            }
        }


        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();
       
        if (touchPos.x > Screen.width / 2 )
        {
                pressed = true;

        }

      }
        if (pressed)
        {
            Shoot();
        }

        
    }


    public void Shoot()
    {
        GameObject bullet = Instantiate(
            bulletPrefab,
            transform.position,
            Quaternion.identity
        );

        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();

        Vector2 direction = transform.up;

        rbBullet.linearVelocity = direction * bulletSpeed;
    }


}