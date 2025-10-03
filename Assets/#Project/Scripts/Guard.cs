using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]

public class Guard : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    public enum GuardState
    {
        Patrol,
        Chase,
    }

    private GuardState state;

    [SerializeField] Transform waypoints;
    private NavMeshAgent agent;

    [Header("Vision")]
    [SerializeField] float maxDistance;
    [SerializeField] float maxAngle;
    [SerializeField] Transform playerTransform;

    private void ChooseNewDestination()
    {
        int index = Random.Range(0, waypoints.childCount);
        Transform dest = waypoints.GetChild(index);
        agent.SetDestination(dest.position);
    }

    private bool CanWeSeeThePlayer()
    {
        RaycastHit hit;
        Vector3 raycastOrigin = transform.position + Vector3.up * 0.3f;
        Vector3 playerDirection = playerTransform.position - transform.position;
        Debug.DrawRay(raycastOrigin, playerDirection, Color.purple);
        if (Physics.Raycast(raycastOrigin, playerDirection, out hit, maxDistance))
        // Raycast returns a boolean, can also out RayCastHit to get hit object info.
        {
            Debug.Log($"We hit {hit.collider.name}");
            // Initially we kept hitting plane, cubes and not player.
            if (hit.collider.CompareTag("Player"))
            {
                if (Vector3.Angle(transform.forward, playerDirection) <= maxAngle)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        state = GuardState.Patrol;
        ChooseNewDestination();
    }

    private void Update()
    {
        switch (state)
        {
            case GuardState.Patrol:
                if (agent.remainingDistance <= 0.5f)
                // if (Vector3.Distance(agent.destination, transform.position) <= 0.5) 
                // = equivalent, remainingDistance is the built-in version.
                {
                    ChooseNewDestination();
                }
                if (CanWeSeeThePlayer())
                {
                    state = GuardState.Chase;
                }
                break;

            case GuardState.Chase:
                agent.SetDestination(playerTransform.position);
                if (agent.remainingDistance <= 1f)
                {
                    Debug.Log("PLAYER CAUGHT");
                    gameManager.PlayerHasLost();
                }
                if (!CanWeSeeThePlayer())
                {
                    state = GuardState.Patrol;
                    ChooseNewDestination();
                }
                break;
        }
    }
}
