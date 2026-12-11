using UnityEngine;
using TMPro;

public class SlingshotController : MonoBehaviour
{
    public float maxForce = 20f;
    public float forceMultiplier = 5f;
    public TextMeshProUGUI forceText;
    public TextMeshProUGUI angleText;
    public float fallRestartY = -12f;

    Rigidbody2D rb;
    bool isDragging;
    bool hasLaunched;
    Camera cam;
    Vector2 startPos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
        rb.gravityScale = 0f;
    }

    void Update()
    {
        if (!hasLaunched && Input.GetMouseButtonDown(0))
        {
            Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
            if (Vector2.Distance(mouseWorld, transform.position) < 2f)
            {
                isDragging = true;
                startPos = transform.position;
            }
        }

        if (isDragging)
        {
            Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
            Vector2 dragVector = startPos - mouseWorld;
            float forceMag = Mathf.Min(dragVector.magnitude * forceMultiplier, maxForce);
            float angle = Mathf.Atan2(dragVector.y, dragVector.x) * Mathf.Rad2Deg;

            if (forceText) forceText.text = $"Force: {forceMag:F1} N";
            if (angleText) angleText.text = $"Angle: {angle:F1}°";

            if (Input.GetMouseButtonUp(0))
            {
                rb.gravityScale = 1f;
                rb.AddForce(dragVector.normalized * forceMag, ForceMode2D.Impulse);
                isDragging = false;
                hasLaunched = true;
                if (forceText) forceText.text = "";
                if (angleText) angleText.text = "";
            }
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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Target"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.LoadNextScene();
            else
                Debug.Log("Target hit - but GameManager missing");
        }
    }
}