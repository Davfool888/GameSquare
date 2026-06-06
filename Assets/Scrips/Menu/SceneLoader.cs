using UnityEngine;
using UnityEngine.SceneManagement;

public class NewEmptyCSharpScript : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void OpenMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToMultiplayer()
    {
        SceneManager.LoadScene("MultiplayerScene");
    }

}
