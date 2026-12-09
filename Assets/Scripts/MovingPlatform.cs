using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float speed = 1.5f;

    private int currentWaypoint;

    private void Start()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        currentWaypoint = Random.Range(0, waypoints.Length);
        speed = Random.Range(0.9f, 1.99f);
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Vector3 targetPosition = waypoints[currentWaypoint].position;
        if ((transform.position - targetPosition).sqrMagnitude > 0.0001f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        }
        else
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        }
    }
}
