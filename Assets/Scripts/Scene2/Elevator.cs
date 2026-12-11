using UnityEngine;

public class Elevator : MonoBehaviour
{
    public Vector2 pointA;
    public Vector2 pointB;
    public float speed = 2f;

    Rigidbody2D rb;
    Vector2 target;
    bool toB = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.isKinematic = true;
        target = pointB;
    }

    void FixedUpdate()
    {
        Vector2 next = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(next);

        if (Vector2.Distance(rb.position, target) < 0.05f)
        {
            toB = !toB;
            target = toB ? pointB : pointA;
        }
    }
}