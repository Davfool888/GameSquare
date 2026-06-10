using TMPro;
using UnityEngine;
using Mirror;

public class NetworkStatusUI : MonoBehaviour
{
    public TMP_Text statusText;

    void Update()
    {
        // estado de la conexion en pantalla
        if (NetworkServer.active && NetworkClient.isConnected)
        {
            statusText.text = "Host iniciado";
        }
        else if (NetworkClient.isConnected)
        {
            statusText.text = "Conectado";
        }
        else
        {
            statusText.text = "No conectado";
        }
    }
}