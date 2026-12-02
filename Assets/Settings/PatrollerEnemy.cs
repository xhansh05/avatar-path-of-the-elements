using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PatrollerEnemy : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float waitTimeAtPoint = 1f;
    [SerializeField] private float stoppingDistance = 0.6f;

    [Header("Contact Damage")]
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private string playerTag = "Player";

    private NavMeshAgent agent;
    private Animator animator;
    private int currentIndex = 0;
    private float waitTimer = 0f;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (agent != null)
        {
            agent.speed = patrolSpeed;
            agent.stoppingDistance = stoppingDistance;
        }
        MoveToCurrentWaypoint();
    }

    private void Update()
    {
        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
        {
            SetMovingAnimation(false);
            return;
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            SetMovingAnimation(false);
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTimeAtPoint)
            {
                waitTimer = 0f;
                currentIndex = (currentIndex + 1) % waypoints.Length;
                MoveToCurrentWaypoint();
            }
        }

        bool isMoving = agent.velocity.sqrMagnitude > 0.05f;
        SetMovingAnimation(isMoving);
    }

    private void MoveToCurrentWaypoint()
    {
        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh) return;
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentIndex];
        if (target != null)
        {
            agent.SetDestination(target.position);
        }
    }

    private void SetMovingAnimation(bool moving)
    {
        if (animator != null)
        {
            animator.SetBool("isMoving", moving);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void TryDamagePlayer(GameObject hitObject)
    {
        if (!hitObject.CompareTag(playerTag)) return;

        PlayerHealth health = hitObject.GetComponentInParent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(contactDamage);
        }
    }
}