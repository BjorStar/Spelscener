using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerPhysics : MonoBehaviour
{
    [Header("Physics")]
    public float gravity = -9.81f;
    public float frictionCoefficient = 0.3f;

    private Vector2 velocity;
    private Vector2 previousPosition;

    private bool airborne = false;
    private bool sliding = false;

    [Header("Platform")]
    public Transform platform;
    public float platformWidth = 12f;

    void Update()
    {
        previousPosition = transform.position;

        if (airborne)
        {
            ApplyGravity();
            Move();
            CheckLanding();
        }
        else if (sliding)
        {
            ApplyFriction();
            Move();
        }
    }

    public void Launch(Vector2 initialVelocity)
    {
        velocity = initialVelocity;
        airborne = true;
        sliding = false;
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
    }

    void Move()
    {
        transform.position += (Vector3)(velocity * Time.deltaTime);
    }

    void CheckLanding()
    {
        if (platform == null) return;

        float platformY = platform.position.y;
        float x = transform.position.x;
        float half = platformWidth / 2f;

        bool crossedPlatform =
            previousPosition.y > platformY &&
            transform.position.y <= platformY &&
            x >= platform.position.x - half &&
            x <= platform.position.x + half;

        if (crossedPlatform)
        {
            transform.position = new Vector2(transform.position.x, platformY);
            velocity = new Vector2(velocity.x, 0f);
            airborne = false;
            sliding = true;
        }
    }

    void ApplyFriction()
{
    velocity.x = Mathf.MoveTowards(velocity.x, 0f, 20f * Time.deltaTime);

    if (Mathf.Abs(velocity.x) < 0.1f)
    {
        velocity = Vector2.zero;
        sliding = false;
        airborne = false;
        Debug.Log("Fully stopped — winning");
        Win();
    }
}

void Win()
{
    int next = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex + 1;
    if (next < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
        UnityEngine.SceneManagement.SceneManager.LoadScene(next);
    else
        Debug.LogError("No next scene in Build Settings");
}
}