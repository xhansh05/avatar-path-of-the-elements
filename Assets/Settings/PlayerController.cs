using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerStatsData stats;

    [Header("Particles")]
    [SerializeField] private ParticleSystem jumpParticlesPrefab;
    [SerializeField] private Transform jumpSpawnPoint;

    private CharacterController controller;
    private Animator animator;
    private Vector3 playerVelocity;
    private bool groundedPlayer;

    private float mobileMoveX;
    private float mobileMoveZ;
    private float btnHorizontal;
    private float btnVertical;

    private Vector3 currentMoveDir = Vector3.zero;
    private bool jumpRequested = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (stats == null) return;

        groundedPlayer = controller.isGrounded;
        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
        }

        float keyX = Input.GetAxisRaw("Horizontal");
        float keyZ = Input.GetAxisRaw("Vertical");

        float targetX = Mathf.Abs(keyX) > 0.01f ? keyX : mobileMoveX;
        float targetZ = Mathf.Abs(keyZ) > 0.01f ? keyZ : mobileMoveZ;

        Vector3 targetDirection = new Vector3(targetX, 0f, targetZ);
        targetDirection = Vector3.ClampMagnitude(targetDirection, 1f);

        currentMoveDir = Vector3.Lerp(currentMoveDir, targetDirection, stats.acceleration * Time.deltaTime);

        controller.Move(currentMoveDir * stats.moveSpeed * Time.deltaTime);

        if (targetDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, stats.rotationSpeed * Time.deltaTime);
        }

        bool isMoving = currentMoveDir.magnitude > 0.1f;
        if (animator != null)
        {
            animator.SetBool("IsMoving", isMoving);
        }

        if ((Input.GetButtonDown("Jump") || jumpRequested) && groundedPlayer)
        {
            Jump();
            jumpRequested = false;
        }
        else if (groundedPlayer)
        {
            jumpRequested = false;
        }

        playerVelocity.y += stats.gravity * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    public void SetButtonDirection(float x, float y, bool pressed)
    {
        if (Mathf.Abs(x) > 0.01f)
        {
            btnHorizontal = pressed ? x : 0f;
        }
        if (Mathf.Abs(y) > 0.01f)
        {
            btnVertical = pressed ? y : 0f;
        }

        SetMobileInput(btnHorizontal, btnVertical);
    }

    public void SetMobileInput(float x, float z)
    {
        mobileMoveX = x;
        mobileMoveZ = z;
    }

    public void TriggerJump()
    {
        jumpRequested = true;
    }

    private void Jump()
    {
        playerVelocity.y += Mathf.Sqrt(stats.jumpHeight * -3.0f * stats.gravity);

        Vector3 spawnPos = jumpSpawnPoint != null ? jumpSpawnPoint.position : transform.position;
        SpawnParticles(jumpParticlesPrefab, spawnPos);

        AudioManager.Instance?.PlayJumpOrMove();
        if (animator != null)
        {
            animator.SetTrigger("JumpTrigger");
        }
    }

    private void SpawnParticles(ParticleSystem prefab, Vector3 position)
    {
        if (prefab == null) return;
        ParticleSystem instance = Instantiate(prefab, position, Quaternion.identity);
        instance.Play();
    }
}