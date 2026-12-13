using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private int attackLevel = 3;
    [SerializeField, Min(1)] private int damagePerHit = 1;
    [SerializeField, Min(0.5f)] private float attackRange = 9f;
    [SerializeField, Min(0.1f)] private float attackCooldown = 0.65f;

    private GameObject jumpButton;
    private Material windMaterial;
    private Transform upperArm, forearm, hand;
    private float castTime;
    public bool Available => LevelManager.Instance != null &&
                             LevelManager.Instance.CurrentLevelNumber == attackLevel;
    private Button attackButton;
    private float cooldownTimer;

    private void Awake()
    {
        var animator = GetComponentInChildren<Animator>();
        if (!animator || !animator.isHuman) return;
        upperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
        forearm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
        hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
    }

    private void Start()
    {
        jumpButton = GameObject.Find("Jump_Button");
        CreateAttackButton();
    }

    private void Update()
    {
        cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);

        bool active = Available;
        if (attackButton && attackButton.gameObject.activeSelf != active)
            attackButton.gameObject.SetActive(active);
        if (jumpButton && jumpButton.activeSelf == active)
            jumpButton.SetActive(!active);
        if (active && Input.GetKeyDown(KeyCode.J)) Attack();
    }

    public void Attack()
    {
        if (!Available || Time.timeScale <= 0f || cooldownTimer > 0f) return;
        if (TryGetComponent<PlayerHealth>(out var health) && health.IsDead) return;
        cooldownTimer = attackCooldown;
        castTime = .4f;
        StartCoroutine(WindBurst(transform.position + Vector3.up * 1.15f, transform.forward));
    }

    private void LateUpdate()
    {
        if (castTime <= 0f || !upperArm || !forearm || !hand || !Available) return;
        castTime = Mathf.Max(0f, castTime - Time.deltaTime);
        float weight = Mathf.Clamp01(Mathf.Min((.4f - castTime) / .1f, castTime / .18f));
        AimArm(upperArm, forearm, weight);
        AimArm(forearm, hand, weight);
    }

    private void AimArm(Transform bone, Transform end, float weight)
    {
        var turn = Quaternion.FromToRotation(end.position - bone.position, transform.forward);
        bone.rotation = Quaternion.Slerp(Quaternion.identity, turn, weight) * bone.rotation;
    }

    private IEnumerator WindBurst(Vector3 origin, Vector3 forward)
    {
        if (!windMaterial) windMaterial = new Material(Shader.Find("Sprites/Default"));
        var wave = new GameObject("WindBurst");
        wave.transform.SetPositionAndRotation(origin, Quaternion.LookRotation(forward));
        const int segments = 48;
        var trails = new LineRenderer[3];
        for (int i = 0; i < trails.Length; i++)
        {
            var line = trails[i] = new GameObject("Gust").AddComponent<LineRenderer>();
            line.transform.SetParent(wave.transform, false);
            line.useWorldSpace = false;
            line.sharedMaterial = windMaterial;
            line.positionCount = segments + 1;
            line.startWidth = .012f;
            line.endWidth = .105f;
            line.startColor = new Color(.2f, .8f, 1f, 0f);
            line.endColor = new Color(.8f, 1f, 1f, .95f);
            for (int j = 0; j <= segments; j++)
            {
                float t = (float)j / segments;
                float angle = (i / 3f + t * .78f) * Mathf.PI * 2f;
                float radius = .36f + t * .5f;
                line.SetPosition(j, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, -1.5f * (1f - t)));
            }
        }

        float distance = 0f;
        while (Available && distance < attackRange)
        {
            yield return null;
            if (Time.deltaTime <= 0f) continue;
            Vector3 previous = origin + forward * distance;
            distance = Mathf.Min(distance + 17f * Time.deltaTime, attackRange);
            Vector3 next = origin + forward * distance;
            wave.transform.position = next;
            wave.transform.localRotation = Quaternion.LookRotation(forward) * Quaternion.Euler(0, 0, distance * 70f);
            wave.transform.localScale = Vector3.one * Mathf.Lerp(.3f, 1f, Mathf.Clamp01(distance / 2f));
            if (Physics.Linecast(previous, next, out var hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(transform) && !hit.collider.GetComponentInParent<EnemyHealth>()) break;
            foreach (var col in Physics.OverlapCapsule(previous, next, .85f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                var enemy = col.GetComponentInParent<EnemyHealth>();
                if (!enemy || enemy.IsDefeated || Vector3.Dot(enemy.transform.position - origin, forward) < 0f) continue;
                enemy.TakeDamage(damagePerHit);
                Destroy(wave);
                yield break;
            }
        }
        Destroy(wave);
    }

    private void OnDestroy()
    {
        if (windMaterial) Destroy(windMaterial);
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
        buttonRect.anchoredPosition = new Vector2(-60f, 30f);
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
        label.text = "AIR";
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
