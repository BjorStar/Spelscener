using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector2 input = new Vector2(h, v);
        if (input.sqrMagnitude > 1f)
            input.Normalize();

        transform.position += (Vector3)(input * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bee"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.RestartScene();
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
        else if (other.CompareTag("Goal"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.LoadNextScene();
            else
                Debug.LogWarning("GameManager missing - cannot load next scene");
        }
    }
}