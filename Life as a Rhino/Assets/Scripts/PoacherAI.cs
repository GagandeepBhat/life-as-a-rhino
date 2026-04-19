using UnityEngine;
using UnityEngine.AI;

public class PoacherAI : MonoBehaviour
{
    private Transform rhino;
    private NavMeshAgent navMeshAgent;
    [SerializeField] private float updateRate = 0.2f;
    [SerializeField] private float stoppingDistance = 4f;
    private float nextUpdateTime;
    public float delayBeforeDeath = 0.4f;

    //Health related variables
    [SerializeField] private float attackRate = 1f;
    [SerializeField] private float damage = 10f;
    private float nextAttackTime;
    private HealthBarController healthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            return;
        }
        rhino = player.transform;
        healthBar = FindObjectOfType<HealthBarController>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.stoppingDistance = stoppingDistance;
    }

    // Update is called once per frame
    void Update()
    {
        if (rhino == null)
            return;

        if (Time.time >= nextUpdateTime)
        {
            float distanceToRhino = Vector3.Distance(transform.position, rhino.position);
            if (distanceToRhino <= stoppingDistance)
            {
                navMeshAgent.isStopped = true;
                navMeshAgent.ResetPath();

                if (Time.time >= nextAttackTime && healthBar != null)
                {
                    transform.LookAt(rhino);
                    healthBar.TakeDamage(damage);
                    nextAttackTime = Time.time + attackRate;
                }
            }
            else
            {
                navMeshAgent.isStopped = false;
                navMeshAgent.SetDestination(rhino.position);
            }

            nextUpdateTime = Time.time + updateRate;
        }
    }
}
