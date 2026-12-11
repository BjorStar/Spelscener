using UnityEngine;

public class GravityBody : MonoBehaviour
{
    public float mass = 1f;
    public static float G = 0.1f; // Tuned constant
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.gravityScale = 0; // Custom gravity
    }

    void FixedUpdate()
    {
        GravityBody[] bodies = FindObjectsOfType<GravityBody>();
        foreach (GravityBody body in bodies)
        {
            if (body != this)
            {
                Vector2 direction = body.transform.position - transform.position;
                float distance = direction.magnitude;
                if (distance > 0.1f)
                {
                    float forceMagnitude = G * (mass * body.mass) / (distance * distance);
                    Vector2 force = direction.normalized * forceMagnitude;
                    rb.AddForce(force);
                }
            }
        }
    }
}
