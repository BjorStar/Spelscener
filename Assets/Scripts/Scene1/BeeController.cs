using UnityEngine;

public class BeeController : MonoBehaviour
{
    public Transform player;
    public float speed = 9f;
    public float slowSpeed = 2.5f;
    public float slowDuration = 2f;

    float currentSpeed;
    float slowTimer;

    void Start()
    {
        currentSpeed = speed;
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f)
                currentSpeed = speed;
        }

        if (player != null)
        {
            Vector2 dir = (player.position - transform.position).normalized;
            transform.position += (Vector3)(dir * currentSpeed * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            currentSpeed = slowSpeed;
            slowTimer = slowDuration;
        }
    }
}