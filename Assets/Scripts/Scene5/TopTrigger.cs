using UnityEngine;
using UnityEngine.SceneManagement;

public class TopWinTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Top trigger hit by: " + other.name);

        // Accept anything that enters the thin top collider
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("Loading next scene");
            SceneManager.LoadScene(next);
        }
        else
        {
            Debug.LogError("No next scene in Build Settings");
        }
    }
}