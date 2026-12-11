using UnityEngine;
using UnityEngine.SceneManagement;

public class BirdFailCheck : MonoBehaviour
{
    public float failY = -30f;   // only fail if you fall well below the platform

    void Update()
    {
        if (transform.position.y < failY)
        {
            Debug.Log("Fell off — restarting");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}