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
        networkDiscovery.OnServerFound.AddListener(OnServerFound);
    }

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
        hostButton.GetComponentInChildren<TMP_Text>().text = "Salir de Host";

        networkManager.StartHost();
        networkDiscovery.AdvertiseServer();
    }

    void StopHost()
    {
        Debug.Log("STOP HOST");

        isHosting = false;
        hostButton.GetComponentInChildren<TMP_Text>().text = "Host";

        networkDiscovery.StopDiscovery();  
        

        networkManager.StopHost();
    }

  
    public void ToggleJoin()
    {
        if (!isSearching)
        {
            StartSearch();
        }
        else
        {
            StopSearch();
        }
    }

    void StartSearch()
    {
        Debug.Log("START SEARCH");

        isSearching = true;
        joinButton.GetComponentInChildren<TMP_Text>().text = "Salir de búsqueda";

        ClearServerList();
        networkDiscovery.StartDiscovery();
    }

    void StopSearch()
    {
        Debug.Log("STOP SEARCH");

        isSearching = false;
        joinButton.GetComponentInChildren<TMP_Text>().text = "Join";

        networkDiscovery.StopDiscovery();
        ClearServerList();
    }

  
    void OnServerFound(ServerResponse info)
    {
        if (!isSearching) return;

        Debug.Log("Server found: " + info.uri);

        GameObject btn = Instantiate(serverButtonPrefab, serverListContent);

        btn.GetComponentInChildren<TMP_Text>().text = info.uri.ToString();

        btn.GetComponent<Button>().onClick.AddListener(() =>
        {
            Connect(info);
        });
    }

    void Connect(ServerResponse info)
    {
        Debug.Log("Connecting to: " + info.uri);

        networkManager.networkAddress = info.uri.Host;
        networkManager.StartClient();
    }

    void ClearServerList()
    {
        foreach (Transform child in serverListContent)
        {
            Destroy(child.gameObject);
        }
    }
}