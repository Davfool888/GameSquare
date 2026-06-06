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

        foreach (IPAddress ip in Dns.GetHostAddresses(Dns.GetHostName()))
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                localIP = ip.ToString();
                break;
            }
        }

        ipText.text = "IP: " + localIP;
    }
}