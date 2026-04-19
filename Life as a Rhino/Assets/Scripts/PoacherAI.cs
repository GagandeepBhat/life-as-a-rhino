using UnityEngine;
using UnityEngine.AI;

public class PoacherAI : MonoBehaviour
{
    private Transform rhino;
    private NavMeshAgent navMeshAgent;
    [SerializeField] private float updateRate = 0.2f;
    [SerializeField] private float stoppingDistance = 4f;
    [SerializeField] private Animator animator;
    [SerializeField] private string speedParameter = "Speed";
    [SerializeField] private string attackParameter = "IsAttacking";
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

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (rhino == null)
        {
            UpdateAnimator(0f, false);
            return;
        }

        float distanceToRhino = Vector3.Distance(transform.position, rhino.position);
        bool isAttacking = distanceToRhino <= stoppingDistance;

        if (Time.time >= nextUpdateTime)
        {
            if (isAttacking)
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

        float normalizedSpeed = 0f;

        if (!isAttacking && navMeshAgent.speed > 0f)
        {
            normalizedSpeed = navMeshAgent.desiredVelocity.magnitude / navMeshAgent.speed;
        }

        UpdateAnimator(normalizedSpeed, isAttacking);
    }

    private void UpdateAnimator(float speed, bool isAttacking)
    {
        if (animator == null)
        {
            return;
        }

        animator.SetFloat(speedParameter, speed);
        animator.SetBool(attackParameter, isAttacking);
    }
}
