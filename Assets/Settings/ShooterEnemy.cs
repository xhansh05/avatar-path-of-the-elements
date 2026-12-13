using UnityEngine;
using UnityEngine.AI;

public class ShooterEnemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float viewDistance = 16f;
    [SerializeField] private float fireCooldown = 1.5f;
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] private float windUpLeadTime = 0.35f;

    private NavMeshAgent agent;
    private Animator animator;
    private float fireTimer = 0f;
    private bool windUpPlayed = false;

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
            agent.stoppingDistance = viewDistance;
        }
    }

    private void Update()
    {
        if (target == null)
        {
            SetShootingAnimation(false);
            return;
        }

        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > viewDistance)
        {
            SetShootingAnimation(false);
            return;
        }

        SetShootingAnimation(true);

        Vector3 lookDir = target.position - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        fireTimer -= Time.deltaTime;

        if (!windUpPlayed && fireTimer <= windUpLeadTime && fireTimer > 0f)
        {
            AudioManager.Instance?.PlayEnemyWindUp();
            windUpPlayed = true;
        }

        if (fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireCooldown;
            windUpPlayed = false;
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;
        Vector3 direction = target.position - firePoint.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;

        Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(direction));
    }

    private void SetShootingAnimation(bool shooting)
    {
        if (animator != null)
        {
            animator.SetBool("isShooting", shooting);
        }
    }
}