using UnityEngine;

public class PlayerPlatformer : MonoBehaviour
{
    public float moveForce = 25f;
    public float maxSpeed = 6f;
    public float jumpForce = 12f;
    public float fallRestartY = -15f;
    public AudioClip coinSound;

    Rigidbody2D rb;
    bool isGrounded;
    CoinManager coinManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coinManager = FindObjectOfType<CoinManager>();

        rb.linearDamping = 8f;
        rb.gravityScale = 2.5f;
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        if (Mathf.Abs(rb.linearVelocity.x) < maxSpeed || Mathf.Sign(horizontal) != Mathf.Sign(rb.linearVelocity.x))
        {
            rb.AddForce(new Vector2(horizontal * moveForce, 0f));
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        if (transform.position.y < fallRestartY)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.RestartScene();
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Platform"))
            isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Platform"))
            isGrounded = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            if (coinSound != null)
                AudioSource.PlayClipAtPoint(coinSound, transform.position);

            Destroy(other.gameObject);

            if (coinManager != null)
                coinManager.CollectCoin();
        }
    }
}