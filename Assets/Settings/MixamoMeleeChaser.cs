using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animator), typeof(NavMeshAgent))]
public class MixamoMeleeChaser : MonoBehaviour
{
    [Header("Цель погони")]
    [SerializeField] private Transform targetPlayer;

    [Header("Движение и дистанции")]
    [SerializeField] private float chaseSpeed = 4.5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float detectionRange = 25f;
    [SerializeField] private float attackRange = 2.0f;

    [Header("Атака и урон")]
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 1.3f;
    [SerializeField] private float hitImpactDelay = 0.35f;
    [SerializeField] private float hitRadius = 2.2f;

    [Header("Параметры Animator")]
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string attackTrigger = "Attack";

    private Animator animator;
    private NavMeshAgent agent;
    private float attackTimer = 0f;
    private bool isAttacking = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = chaseSpeed;
        agent.acceleration = 32f;
        agent.stoppingDistance = attackRange * 0.9f;
        agent.updateRotation = false;

        if (targetPlayer == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                targetPlayer = playerObj.transform;
            }
            else
            {
                PlayerController pc = FindAnyObjectByType<PlayerController>();
                if (pc != null) targetPlayer = pc.transform;
            }
        }
    }

    private void Update()
    {
        attackTimer -= Time.deltaTime;
        if (!agent.isOnNavMesh)
        {
            SetSpeed(0f);
            return;
        }

        Vector3 direction = targetPlayer != null ? targetPlayer.position - transform.position : Vector3.zero;
        direction.y = 0f;
        float distance = direction.magnitude;
        bool inRange = targetPlayer != null && distance <= detectionRange;
        bool chase = inRange && !isAttacking && distance > attackRange;
        agent.isStopped = !chase;

        if (chase)
        {
            if (!agent.pathPending && (!agent.hasPath || (agent.destination - targetPlayer.position).sqrMagnitude > 0.09f))
                agent.SetDestination(targetPlayer.position);
            FaceDirection(agent.desiredVelocity);
            SetSpeed(agent.velocity.magnitude);
            return;
        }

        SetSpeed(0f);
        if (!inRange) return;

        FaceDirection(direction);
        if (!isAttacking && attackTimer <= 0f)
        {
            StartCoroutine(PerformMeleeAttack());
        }
    }

    private void FaceDirection(Vector3 flatDir)
    {
        if (flatDir.sqrMagnitude < 0.0001f) return;
        Quaternion targetRot = Quaternion.LookRotation(flatDir.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    private IEnumerator PerformMeleeAttack()
    {
        isAttacking = true;
        attackTimer = attackCooldown;
        SetSpeed(0f);

        animator.SetTrigger(Animator.StringToHash(attackTrigger));

        if (hitImpactDelay > 0f)
        {
            yield return new WaitForSeconds(hitImpactDelay);
        }

        if (targetPlayer != null)
        {
            float distToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
            if (distToPlayer <= hitRadius)
            {
                DealDamageToPlayer(targetPlayer.gameObject);
            }
        }

        float remainingTime = Mathf.Max(0f, attackCooldown - hitImpactDelay);
        if (remainingTime > 0f)
        {
            yield return new WaitForSeconds(remainingTime);
        }

        isAttacking = false;
    }

    private void DealDamageToPlayer(GameObject playerObj)
    {
        PlayerHealth playerHealth = playerObj.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null)
        {
            playerHealth = FindAnyObjectByType<PlayerHealth>();
        }

        if (playerHealth == null) return;

        string[] methodNames = { "TakeDamage", "Damage", "ApplyDamage", "Hit" };
        BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        foreach (string methodName in methodNames)
        {
            MethodInfo method = playerHealth.GetType().GetMethod(methodName, flags, null, new[] { typeof(int) }, null);
            if (method != null)
            {
                method.Invoke(playerHealth, new object[] { attackDamage });
                return;
            }
        }
    }

    private void SetSpeed(float value)
    {
        animator.SetFloat(Animator.StringToHash(speedParam), value);
    }
}