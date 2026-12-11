using UnityEngine;

public class StayOnPlatform : MonoBehaviour
{
    Rigidbody2D rb;
    Rigidbody2D platformRb;
    bool onPlatform;
    Vector2 lastPlatformPos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            platformRb = collision.rigidbody;
            if (platformRb != null)
                lastPlatformPos = platformRb.position;
            onPlatform = true;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
            onPlatform = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            onPlatform = false;
            platformRb = null;
        }
    }

    void FixedUpdate()
    {
        if (onPlatform && platformRb != null)
        {
            Vector2 platformDelta = platformRb.position - lastPlatformPos;
            lastPlatformPos = platformRb.position;

            // Only carry the player when they are not pressing left/right
            float input = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(input) < 0.1f)
            {
                rb.position += platformDelta;
            }
        }
    }
}