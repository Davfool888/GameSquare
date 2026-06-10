using UnityEngine;
using Mirror;

public class GameManager : MonoBehaviour
{
    [Header("Local Player")]
    public GameObject playerLocalPrefab;

    [Header("Bullets")]
    public GameObject bulletPrefab;

    [Header("Portal Spawns")]
    public Transform spawnTop;
    public Transform spawnBottom;

    void Start()
    {
        Debug.Log("=== GAME MANAGER START ===");

        // limpia los players que crea mirror
        RemoveNetworkPlayers();

        // crea el player que controla este dispositivo
        SpawnLocalPlayer();

        NetworkClient.RegisterHandler<PortalBulletMessage>(
            OnPortalBulletReceived
        );

        if (NetworkServer.active)
        {
            NetworkServer.RegisterHandler<PortalBulletMessage>(
                OnPortalBulletReceivedOnServer
            );
        }
    }

    // =====================================
    // CLIENTE RECIBE PORTAL BULLET
    // =====================================

    void OnPortalBulletReceived(
    PortalBulletMessage msg
)
    {
        Debug.Log(
            "CLIENTE RECIBIÓ PORTAL BULLET"
        );

        if (bulletPrefab == null)
            return;

        Vector3 spawnPosition;

        // aparece en el portal contrario
        if (msg.fromTop)
        {
            spawnPosition =
                new Vector3(
                    msg.impactX,
                    spawnBottom.position.y,
                    0f
                );
        }
        else
        {
            spawnPosition =
                new Vector3(
                    msg.impactX,
                    spawnTop.position.y,
                    0f
                );
        }

        GameObject bullet =
            Instantiate(
                bulletPrefab,
                spawnPosition,
                Quaternion.identity
            );

        BulletPortal portal =
            bullet.GetComponent<BulletPortal>();

        if (portal != null)
        {
            // evita que vuelva a entrar a otro portal
            portal.canPortal = false;

            portal.direction =
                msg.direction;

            portal.speed =
                msg.speed;
        }

        // gira la bala segun la direccion
        float angle =
            Mathf.Atan2(
                msg.direction.y,
                msg.direction.x
            ) * Mathf.Rad2Deg - 90f;

        bullet.transform.rotation =
            Quaternion.Euler(
                0,
                0,
                angle
            );
    }

    // =====================================
    // SERVIDOR RECIBE PORTAL BULLET
    // =====================================

    void OnPortalBulletReceivedOnServer(
    NetworkConnectionToClient conn,
    PortalBulletMessage msg
)
    {
        Debug.Log(
            "SERVIDOR RECIBIÓ PORTAL BULLET"
        );

        foreach (NetworkConnectionToClient connection
            in NetworkServer.connections.Values)
        {
            if (connection == null)
                continue;

            // no reenviar al que la envio
            if (connection.connectionId == conn.connectionId)
                continue;

            connection.Send(msg);
        }
    }

    // =====================================
    // ENVIAR PORTAL BULLET
    // =====================================

    public static void SendPortalBullet(
        Vector2 direction,
        float speed,
        bool fromTop,
        float impactX
    )
    {
        if (!NetworkClient.isConnected)
            return;

        // prepara los datos para enviarlos
        PortalBulletMessage msg =
            new PortalBulletMessage
            {
                direction = direction,
                speed = speed,
                fromTop = fromTop,
                impactX = impactX
            };

        NetworkClient.Send(msg);

        Debug.Log(
            "PORTAL BULLET ENVIADA X = "
            + impactX
        );
    }

    // =====================================
    // ELIMINAR PLAYERS MIRROR
    // =====================================

    void RemoveNetworkPlayers()
    {
        PlayerController[] players =
            FindObjectsByType<PlayerController>(
                FindObjectsSortMode.None
            );

        Debug.Log(
            "Players Mirror encontrados: "
            + players.Length
        );

        foreach (PlayerController player in players)
        {
            Destroy(
                player.gameObject
            );
        }
    }

    // =====================================
    // CREAR PLAYER LOCAL
    // =====================================

    void SpawnLocalPlayer()
    {
        if (playerLocalPrefab == null)
        {
            Debug.LogError(
                "PlayerLocalPrefab no asignado"
            );

            return;
        }

        Instantiate(
            playerLocalPrefab,
            Vector3.zero,
            Quaternion.identity
        );

        Debug.Log(
            "PlayerLocal creado"
        );
    }
}