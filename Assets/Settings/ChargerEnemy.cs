using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ChargerEnemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float normalSpeed = 2.5f;
    [SerializeField] private float chaseSpeed = 6f;
    [SerializeField] private float viewDistance = 14f;
    [SerializeField] private float attackDistance = 1.8f;
    [SerializeField] private float windUpCooldown = 1.5f;

    private NavMeshAgent agent;
    private Animator animator;
    private float windUpTimer = 0f;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }

        if (agent != null)
        {
            agent.speed = normalSpeed;
            agent.stoppingDistance = attackDistance;
        }
    }

    private void Update()
    {
        windUpTimer -= Time.deltaTime;

        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
        {
            SetChasingAnimation(false);
            return;
        }

        if (target == null)
        {
            SetChasingAnimation(false);
            return;
        }

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= viewDistance)
        {
            if (distance <= attackDistance && windUpTimer <= 0f)
            {
                AudioManager.Instance?.PlayEnemyWindUp();
                windUpTimer = windUpCooldown;
            }

            agent.speed = chaseSpeed;
            agent.SetDestination(target.position);
            SetChasingAnimation(true);
        }
        else
        {
            agent.speed = normalSpeed;
            agent.ResetPath();
            SetChasingAnimation(false);
        }
    }

    private void SetChasingAnimation(bool chasing)
    {
        if (animator != null)
        {
            animator.SetBool("isChasing", chasing);
        }
    }
}