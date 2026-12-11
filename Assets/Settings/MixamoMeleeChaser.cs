using System.Collections;
using System.Reflection;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class MixamoMeleeChaser : MonoBehaviour
{
    [Header("Цель погони")]
    [SerializeField] private Transform targetPlayer;

    [Header("Движение и дистанции")]
    [SerializeField] private float chaseSpeed = 4.5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float detectionRange = 25f;
    [SerializeField] private float attackRange = 2.0f;
    [SerializeField] private float gravity = -20f;

    [Header("Атака и урон")]
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 1.3f;
    [SerializeField] private float hitImpactDelay = 0.35f;
    [SerializeField] private float hitRadius = 2.2f;

    [Header("Параметры Animator")]
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string attackTrigger = "Attack";

    private Animator animator;
    private CharacterController characterController;
    private float verticalVelocity = 0f;
    private float attackTimer = 0f;
    private bool isAttacking = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();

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
        ApplyGravity();

        if (targetPlayer == null)
        {
            SetSpeed(0f);
            return;
        }

        Vector3 toPlayer = targetPlayer.position - transform.position;
        Vector3 flatDir = new Vector3(toPlayer.x, 0f, toPlayer.z);
        float distance = flatDir.magnitude;

        if (distance > detectionRange)
        {
            SetSpeed(0f);
            return;
        }

        FaceDirection(flatDir);

        if (isAttacking)
        {
            SetSpeed(0f);
            return;
        }

        if (distance > attackRange)
        {
            MoveTowardPlayer(flatDir);
        }
        else
        {
            SetSpeed(0f);
            if (attackTimer <= 0f)
            {
                StartCoroutine(PerformMeleeAttack());
            }
        }
    }

    private void ApplyGravity()
    {
        if (characterController != null && characterController.enabled)
        {
            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
            else
            {
                verticalVelocity += gravity * Time.deltaTime;
            }

            characterController.Move(Vector3.up * verticalVelocity * Time.deltaTime);
        }
        else if (Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 10f))
        {
            Vector3 pos = transform.position;
            pos.y = Mathf.MoveTowards(pos.y, hit.point.y, 25f * Time.deltaTime);
            transform.position = pos;
        }
    }

    private void MoveTowardPlayer(Vector3 flatDir)
    {
        if (flatDir.sqrMagnitude < 0.0001f)
        {
            SetSpeed(0f);
            return;
        }

        Vector3 step = flatDir.normalized * chaseSpeed * Time.deltaTime;

        if (characterController != null && characterController.enabled)
        {
            characterController.Move(step);
        }
        else
        {
            transform.position += step;
        }

        SetSpeed(chaseSpeed);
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