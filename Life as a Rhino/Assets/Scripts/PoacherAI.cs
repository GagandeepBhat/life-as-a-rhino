using UnityEngine;
using UnityEngine.AI;

public class PoacherAI : MonoBehaviour
{
    public Transform rhino;
    private NavMeshAgent navMeshAgent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
