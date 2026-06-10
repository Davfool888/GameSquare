using UnityEngine;

public class BulletPortal : MonoBehaviour
{
    public float speed = 10f;

    public Vector2 direction;

    // evita que la bala vuelva a entrar a un portal
    public bool canPortal = true;

    void Update()
    {
        // mueve la bala
        transform.position +=
            (Vector3)(
                direction *
                speed *
                Time.deltaTime
            );
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!canPortal)
        {
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("WallTop"))
        {
            // envia la bala al otro lado
            Debug.Log(
                "PORTAL TOP X = "
                + transform.position.x
            );

            GameManager.SendPortalBullet(
                direction,
                speed,
                true,
                transform.position.x
            );

            Destroy(gameObject);
        }

        if (other.CompareTag("WallBottom"))
        {
            // envia la bala al otro lado
            Debug.Log(
                "PORTAL BOTTOM X = "
                + transform.position.x
            );

            GameManager.SendPortalBullet(
                direction,
                speed,
                false,
                transform.position.x
            );

            Destroy(gameObject);
        }
    }
}