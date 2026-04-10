using UnityEngine;
using UnityEngine.AI;

public class PoacherAI : MonoBehaviour
{
    private Transform rhino;
    private NavMeshAgent navMeshAgent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rhino = GameObject.FindWithTag("Player").transform;
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rhino != null)
        {
            navMeshAgent.SetDestination(rhino.position);
        }
    }
}
