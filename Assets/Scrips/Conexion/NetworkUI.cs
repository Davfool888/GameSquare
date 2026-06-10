using UnityEngine;
using Mirror;
using TMPro;

public class NetworkUI : MonoBehaviour
{
    public NetworkManager manager;
    public TMP_InputField ipInput;

    public void Host()
    {
        // inicia el servidor y cliente local
        manager.StartHost();
    }

    public void Join()
    {
        // usa la ip escrita para conectarse
        manager.networkAddress = ipInput.text;
        manager.StartClient();
    }
}