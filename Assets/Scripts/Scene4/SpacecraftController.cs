using UnityEngine;

public class SpacecraftController : MonoBehaviour
{
    public float thrustForce = 8f;          // lower = slower acceleration
    public float maxSpeed = 6f;             // hard speed cap
    public float dragAmount = 1.5f;         // higher = stops sooner / smoother

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = dragAmount;
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector2 thrust = new Vector2(h, v);

        // Only apply force if under max speed (or reversing)
        if (rb.linearVelocity.magnitude < maxSpeed || Vector2.Dot(rb.linearVelocity, thrust) < 0f)
        {
            rb.AddForce(thrust * thrustForce);
        }

        // Safety restart if you fly too far
        if (transform.position.magnitude > 250f)
        {
            Restart();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Pluto" || collision.gameObject.CompareTag("Pluto"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.LoadNextScene();
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex + 1);
        }
        else if (collision.gameObject.CompareTag("Planet"))
        {
            Restart();
        }
    }

    void Restart()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartScene();
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
