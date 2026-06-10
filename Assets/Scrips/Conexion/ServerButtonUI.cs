using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Mirror;

public class ServerButtonUI : MonoBehaviour
{
    public TMP_Text ipText;
    private string ipAddress;

    public void Setup(string ip, System.Action<string> onClickConnect)
    {
        // guarda la ip del server
        ipAddress = ip;

        ipText.text = ip;

        // asigna la accion al boton
        GetComponent<Button>().onClick.AddListener(() =>
        {
            onClickConnect?.Invoke(ipAddress);
        });
    }
}