using UnityEngine;
using UnityEngine.AI;

public class BossPatrol : MonoBehaviour
{
    public float patrolRadius = 0f;
    public float waitTime = 0f;

    public BoxCollider patrolArea;

    private NavMeshAgent agent;
    private float waitTimer;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        SetRandomDestination();
        
    }

    void Update()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                SetRandomDestination();
                waitTimer = 0f;
            }
        }
        
    }

    void SetRandomDestination()
    {
        Bounds bounds = patrolArea.bounds;

        Vector3 randomPosition = new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            transform.position.y,
            Random.Range(bounds.min.z, bounds.max.z)
        );

        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomPosition, out hit, 5f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}
