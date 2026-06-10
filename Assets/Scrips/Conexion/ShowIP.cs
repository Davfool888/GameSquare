using TMPro;
using UnityEngine;
using System.Net;
using System.Net.Sockets;

public class ShowIP : MonoBehaviour
{
    public TMP_Text ipText;

    void Start()
    {
        string localIP = "No encontrada";

        // busca la ip local del dispositivo
        foreach (IPAddress ip in Dns.GetHostAddresses(Dns.GetHostName()))
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                localIP = ip.ToString();
                break;
            }
        }

        // muestra la ip en pantalla
        ipText.text = "IP: " + localIP;
    }
}