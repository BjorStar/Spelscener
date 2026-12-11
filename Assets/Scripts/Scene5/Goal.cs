using UnityEngine;
using UnityEngine.SceneManagement;

public class ForceWin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Goal touched by: " + other.name);
        
        // Load next scene no matter what
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            Debug.Log("No next scene in Build Settings");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Goal collided with: " + collision.gameObject.name);
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
    }
}