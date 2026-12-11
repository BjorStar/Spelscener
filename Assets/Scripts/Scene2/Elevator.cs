using UnityEngine;

public class Elevator : MonoBehaviour
{
    public Vector2 pointA;
    public Vector2 pointB;
    public float speed = 2f;
    private Vector2 target;
    private bool goingToB = true;

    void Start()
    {
        target = pointB;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, target) < 0.1f)
        {
            goingToB = !goingToB;
            target = goingToB ? pointB : pointA;
        }
    }
}
