using UnityEngine;
using UnityEngine.AI;

public class BossPatrol : MonoBehaviour
{
    public float patrolRadius = 0f;
    public float waitTime = 0f;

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
        Vector3 randomDirection =
            Random.insideUnitSphere * patrolRadius;

        randomDirection += transform.position;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomDirection, out hit, patrolRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}
