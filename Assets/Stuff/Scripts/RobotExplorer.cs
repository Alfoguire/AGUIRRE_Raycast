using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class RobotExplorer : MonoBehaviour
{
    [Header("Waypoints")]
    public List<Transform> waypoints;
    public float waypointTolerance = 0.8f;

    [Header("Movement")]
    public float moveSpeed = 3.5f;
    public float rotationSpeed = 8f;

    [Header("Obstacle Avoidance (Raycast)")]
    public float raycastDistance = 2f;
    public float avoidAngle = 45f;
    public LayerMask obstacleLayer;

    [Header("State (read-only)")]
    public string currentState = "Moving";

    private NavMeshAgent agent;
    private int currentWaypoint = 0;
    private bool reachedGoal = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        agent.angularSpeed = 300f;
        agent.stoppingDistance = waypointTolerance;

        if (waypoints.Count > 0)
            SetNextWaypoint();
    }

    void Update()
    {
        if (reachedGoal) return;

        CheckObstaclesWithRaycast();
        CheckWaypointReached();
    }

    void SetNextWaypoint()
    {
        if (currentWaypoint >= waypoints.Count) return;
        agent.SetDestination(waypoints[currentWaypoint].position);
        currentState = "Moving";
    }

    void CheckWaypointReached()
    {
        if (agent.pathPending) return;
        if (agent.remainingDistance <= waypointTolerance)
        {
            currentWaypoint++;
            if (currentWaypoint >= waypoints.Count)
            {
                currentState = "Reached Goal";
                reachedGoal = true;
                GameManager.Instance.ShowWin();
                return;
            }
            SetNextWaypoint();
        }
    }

    void CheckObstaclesWithRaycast()
    {
        Vector3 forward = transform.forward;
        Vector3 origin = transform.position + Vector3.up * 0.5f;

        bool hitForward = Physics.Raycast(origin, forward, raycastDistance, obstacleLayer);
        bool hitLeft = Physics.Raycast(origin, Quaternion.Euler(0, -avoidAngle, 0) * forward, raycastDistance, obstacleLayer);
        bool hitRight = Physics.Raycast(origin, Quaternion.Euler(0, avoidAngle, 0) * forward, raycastDistance, obstacleLayer);

        Debug.DrawRay(origin, forward * raycastDistance, hitForward ? Color.red : Color.green);
        Debug.DrawRay(origin, Quaternion.Euler(0, -avoidAngle, 0) * forward * raycastDistance, hitLeft ? Color.red : Color.yellow);
        Debug.DrawRay(origin, Quaternion.Euler(0, avoidAngle, 0) * forward * raycastDistance, hitRight ? Color.red : Color.yellow);

        if (hitForward || hitLeft || hitRight)
        {
            currentState = "Avoiding Obstacle";

            if (currentWaypoint < waypoints.Count)
            {
                agent.SetDestination(waypoints[currentWaypoint].position);
            }
        }
        else
        {
            if (currentState == "Avoiding Obstacle")
                currentState = "Moving";
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, waypointTolerance);
    }
}