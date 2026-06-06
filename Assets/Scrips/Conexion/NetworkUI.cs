using UnityEngine;
using Mirror;
using TMPro;

public class NetworkUI : MonoBehaviour
{
    public NetworkManager manager;
    public TMP_InputField ipInput;

    public void Host()
    {
        Debug.Log("Iniciando Host");
        manager.StartHost();
    }

    public void Join()
    {
        Debug.Log("Intentando conectar a: " + ipInput.text);

        manager.networkAddress = ipInput.text;
        manager.StartClient();
    }

}
