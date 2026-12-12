using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private int attackLevel = 3;
    [SerializeField, Min(1)] private int damagePerHit = 1;
    [SerializeField, Min(0.5f)] private float attackRange = 2.6f;
    [SerializeField, Min(0.1f)] private float attackCooldown = 0.65f;

    private Animator animator;
    private Button attackButton;
    private float cooldownTimer;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        CreateAttackButton();
    }

    private void Update()
    {
        cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);

        bool attackAvailable = LevelManager.Instance != null &&
                               LevelManager.Instance.CurrentLevelNumber == attackLevel;

        if (attackButton != null && attackButton.gameObject.activeSelf != attackAvailable)
        {
            attackButton.gameObject.SetActive(attackAvailable);
        }

        if (attackAvailable && Input.GetKeyDown(KeyCode.J))
        {
            Attack();
        }
    }

    public void Attack()
    {
        if (Time.timeScale <= 0f || cooldownTimer > 0f) return;
        if (LevelManager.Instance == null || LevelManager.Instance.CurrentLevelNumber != attackLevel) return;

        cooldownTimer = attackCooldown;
        PlayAttackAnimation();
        HitNearestEnemy();
    }

    private void HitNearestEnemy()
    {
        Vector3 origin = transform.position + Vector3.up;
        Collider[] nearbyColliders = Physics.OverlapSphere(
            origin,
            attackRange,
            Physics.AllLayers,
            QueryTriggerInteraction.Ignore
        );

        EnemyHealth nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider nearbyCollider in nearbyColliders)
        {
            EnemyHealth enemy = nearbyCollider.GetComponentInParent<EnemyHealth>();
            if (enemy == null || enemy.IsDefeated) continue;

            Vector3 direction = enemy.transform.position - transform.position;
            direction.y = 0f;
            float distance = direction.magnitude;

            if (distance > attackRange || distance <= 0.001f) continue;
            if (Vector3.Dot(transform.forward, direction / distance) < 0.15f) continue;

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null)
        {
            nearestEnemy.TakeDamage(damagePerHit);
        }
    }

    private void PlayAttackAnimation()
    {
        if (animator == null) return;

        int attackState = Animator.StringToHash("Base Layer.Jump Attack");
        if (animator.HasState(0, attackState))
        {
            animator.Play(attackState, 0, 0f);
        }
    }

    private void CreateAttackButton()
    {
        GameObject safeArea = GameObject.Find("SafeArea");
        if (safeArea == null) return;

        GameObject buttonObject = new GameObject(
            "Attack_Button",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button)
        );

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.SetParent(safeArea.transform, false);
        buttonRect.anchorMin = new Vector2(1f, 0f);
        buttonRect.anchorMax = new Vector2(1f, 0f);
        buttonRect.pivot = new Vector2(1f, 0f);
        buttonRect.anchoredPosition = new Vector2(-70f, 220f);
        buttonRect.sizeDelta = new Vector2(160f, 160f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.12f, 0.42f, 0.82f, 0.92f);

        attackButton = buttonObject.GetComponent<Button>();
        attackButton.targetGraphic = buttonImage;
        attackButton.onClick.AddListener(Attack);
        buttonObject.SetActive(false);

        GameObject labelObject = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI)
        );
        labelObject.transform.SetParent(buttonObject.transform, false);

        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.text = "ATTACK";
        label.fontSize = 26f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;
        label.font = TMP_Settings.defaultFontAsset;
        if (label.font == null)
        {
            label.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        }
    }
}
