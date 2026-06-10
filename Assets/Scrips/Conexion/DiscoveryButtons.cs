using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Mirror;
using Mirror.Discovery;

public class DiscoveryButtons : MonoBehaviour
{
    [Header("Mirror")]
    public NetworkManager networkManager;
    public NetworkDiscovery networkDiscovery;

    [Header("UI")]
    public Button hostButton;
    public Button joinButton;
    public GameObject serverButtonPrefab;
    public Transform serverListContent;

    private bool isHosting = false;
    private bool isSearching = false;

    void Start()
    {
        // escucha servidores encontrados en red local
        networkDiscovery.OnServerFound.AddListener(OnServerFound);
    }

    // =========================
    // HOST
    // =========================
    public void ToggleHost()
    {
        Debug.Log("TOGGLE HOST PRESSED");

        if (!isHosting)
            StartHost();
        else
            StopHost();
    }

    void StartHost()
    {
        Debug.Log("START HOST");

        isHosting = true;

        // cambia texto del boton host
        hostButton.GetComponentInChildren<TMP_Text>().text = "Salir de Host";

        // inicia el servidor y cliente
        networkManager.StartHost();

        // manda a todos al lobby
        networkManager.ServerChangeScene("LobbyScene");

        // anuncia el server en la red local
        networkDiscovery.AdvertiseServer();
    }

    void StopHost()
    {
        Debug.Log("STOP HOST");

        isHosting = false;

        // vuelve el boton a estado normal
        hostButton.GetComponentInChildren<TMP_Text>().text = "Host";

        networkDiscovery.StopDiscovery();

        networkManager.StopHost();
    }

    // =========================
    // JOIN
    // =========================
    public void ToggleJoin()
    {
        if (!isSearching)
            StartSearch();
        else
            StopSearch();
    }

    void StartSearch()
    {
        Debug.Log("START SEARCH");

        isSearching = true;

        // cambia texto del boton join
        joinButton.GetComponentInChildren<TMP_Text>().text = "Salir de búsqueda";

        ClearServerList();
        networkDiscovery.StartDiscovery();
    }

    void StopSearch()
    {
        Debug.Log("STOP SEARCH");

        isSearching = false;

        // vuelve texto del boton join
        joinButton.GetComponentInChildren<TMP_Text>().text = "Join";

        networkDiscovery.StopDiscovery();
        ClearServerList();
    }

    // =========================
    // SERVERS FOUND
    // =========================
    void OnServerFound(ServerResponse info)
    {
        if (!isSearching) return;

        Debug.Log("Server found: " + info.uri);

        GameObject btn = Instantiate(serverButtonPrefab, serverListContent);

        btn.GetComponentInChildren<TMP_Text>().text = info.uri.Host;

        btn.GetComponent<Button>().onClick.AddListener(() =>
        {
            Connect(info);
        });
    }

    // =========================
    // CONNECT
    // =========================
    void Connect(ServerResponse info)
    {
        Debug.Log("Connecting to: " + info.uri);

        networkManager.networkAddress = info.uri.Host;

        networkManager.StartClient();
    }

    // =========================
    // CLEAN UI
    // =========================
    void ClearServerList()
    {
        foreach (Transform child in serverListContent)
        {
            Destroy(child.gameObject);
        }
    }
}