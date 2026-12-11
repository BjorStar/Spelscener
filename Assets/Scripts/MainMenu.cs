using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        Debug.Log("Loading game...");
        SceneManager.LoadScene(1); // index 1 = your first gameplay scene
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}