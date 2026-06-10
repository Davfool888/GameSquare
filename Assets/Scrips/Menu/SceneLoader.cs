using UnityEngine;
using UnityEngine.SceneManagement;

public class NewEmptyCSharpScript : MonoBehaviour
{
    public void PlayGame()
    {
        // carga la escena del juego
        SceneManager.LoadScene("Game");
    }

    public void OpenMenu()
    {
        // vuelve al menu principal
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToMainMenu()
    {
        // abre el menu principal
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToMultiplayer()
    {
        // entra al modo multijugador
        SceneManager.LoadScene("MultiplayerScene");
    }
}