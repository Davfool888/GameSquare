using Mirror;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : MonoBehaviour
{
    // evita cargar la escena varias veces
    private bool loadingScene = false;

    [Header("UI")]
    public Button playButton;

    public void OnClickPlay()
    {
        Debug.Log("BOTON JUGAR PRESIONADO");

        if (loadingScene)
        {
            Debug.Log("Ya se está cargando una escena");
            return;
        }

        // solo el host puede iniciar la partida
        if (!NetworkServer.active)
        {
            Debug.Log("Solo el Host puede iniciar la partida");
            return;
        }

        loadingScene = true;

        if (playButton != null)
        {
            // bloquea el boton despues del click
            playButton.interactable = false;
        }
        else
        {
            Debug.LogWarning("PlayButton no está asignado en el Inspector");
        }

        if (NetworkManager.singleton == null)
        {
            Debug.LogError("NetworkManager.singleton es NULL");
            return;
        }

        Debug.Log("Cambiando a GameScene");

        // envia a todos los jugadores a la partida
        NetworkManager.singleton.ServerChangeScene("GameScene");
    }
}