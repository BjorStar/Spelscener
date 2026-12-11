using UnityEngine;

public class PlatformRider : MonoBehaviour
{
    Rigidbody2D rb;
    Rigidbody2D platformRb;
    Vector2 lastPlatformPos;
    bool riding;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Platform"))
        {
            platformRb = col.rigidbody;
            if (platformRb != null)
            {
                lastPlatformPos = platformRb.position;
                riding = true;
            }
        }
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Platform"))
        {
            riding = false;
            platformRb = null;
        }
    }

    void FixedUpdate()
    {
        if (!riding || platformRb == null) return;

        Vector2 delta = platformRb.position - lastPlatformPos;
        lastPlatformPos = platformRb.position;

        // Move the player by exactly the same amount the platform moved
        rb.MovePosition(rb.position + delta);

        // Kill leftover horizontal drift when not pressing keys
        if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) < 0.1f)
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }
}