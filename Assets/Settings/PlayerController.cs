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

    private float thirdLevelYaw;
    public Quaternion ThirdLevelHeading => Quaternion.Euler(0f, thirdLevelYaw, 0f);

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

        // Keep movement relative to the rear camera, including strafing and backing up.
        if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevelNumber == 3)
        {
            // The parish path runs along +Z. Only explicit look input changes heading.
            if (Time.timeScale > 0f) thirdLevelYaw += ReadTurnDegrees();
            transform.rotation = ThirdLevelHeading;
        }
        else
        {
            thirdLevelYaw = 0f;
            if (!FacingLocked && Time.timeScale > 0f)
                transform.Rotate(0f, ReadTurnDegrees(), 0f, Space.World);
        }

        controller.Move(transform.TransformDirection(currentMoveDir) * stats.moveSpeed * Time.deltaTime);

        bool isMoving = currentMoveDir.magnitude > 0.1f;
        if (animator != null)
        {
            animator.SetBool("IsMoving", isMoving);
        }

        bool jumpPressed = Input.GetButtonDown("Jump") || jumpRequested;
        if (jumpPressed && TryGetComponent<PlayerAttack>(out var attack) && attack.Available)
        {
            jumpRequested = false;
            attack.Attack();
        }
        else if (jumpPressed && groundedPlayer)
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

    public bool FacingLocked { get; set; }
    private int? turnFinger;

    private float ReadTurnDegrees()
    {
        if (Input.touchCount == 0)
        {
            turnFinger = null;
            return Input.GetMouseButton(1) ? Input.GetAxisRaw("Mouse X") * 3f : 0f;
        }

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began && !turnFinger.HasValue &&
                touch.position.x > Screen.width * 0.5f &&
                (UnityEngine.EventSystems.EventSystem.current == null ||
                 !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(touch.fingerId)))
                turnFinger = touch.fingerId;

            if (touch.fingerId != turnFinger) continue;
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                turnFinger = null;
            else if (touch.phase == TouchPhase.Moved)
                return touch.deltaPosition.x * 180f / Screen.width;
        }
        return 0f;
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