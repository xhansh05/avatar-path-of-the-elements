using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class FinalLevelWinUI : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    [SerializeField] private EnemyHealth finalEnemy;

    private bool enemyDefeated;
    private bool won;
    private Transform rings;
    private Material glow;

    private bool Unlocked
    {
        get
        {
            var level = LevelManager.Instance;
            return enemyDefeated && level != null && level.CurrentLevelNumber == 3 &&
                   level.GetCollectedScrolls() >= level.GetRequiredScrolls();
        }
    }

    private void Awake()
    {
        winPanel.SetActive(false);
        finalEnemy.Defeated += OnEnemyDefeated;

        // Keep the trigger active while locked so unlocking never counts as entering.
        var entrance = gameObject.AddComponent<BoxCollider>();
        entrance.isTrigger = true;
        entrance.size = new Vector3(1.85f, 3f, .35f);
        entrance.center = Vector3.up * 1.5f;
    }

    private void OnEnemyDefeated() => enemyDefeated = true;

    private void OnDestroy()
    {
        if (finalEnemy) finalEnemy.Defeated -= OnEnemyDefeated;
        if (glow) Destroy(glow);
    }

    private void Update()
    {
        if (won || !Unlocked) return;
        if (!rings) OpenPortal();
        rings.Rotate(Vector3.forward, 48f * Time.deltaTime);
    }

    private void OpenPortal()
    {
        var oval = new GameObject("Portal light").transform;
        oval.SetParent(transform, false);
        oval.localPosition = Vector3.up * 1.48f;
        oval.localScale = new Vector3(1.04f, 1.48f, 1);
        rings = new GameObject("Rings").transform;
        rings.SetParent(oval, false);
        glow = new Material(Shader.Find("Sprites/Default"));
        for (int i = 0; i < 4; i++)
        {
            var line = new GameObject("Arc").AddComponent<LineRenderer>();
            line.transform.SetParent(rings, false);
            line.sharedMaterial = glow;
            line.useWorldSpace = false;
            line.loop = i == 0;
            line.positionCount = 64;
            line.startWidth = i == 0 ? .065f : .012f;
            line.endWidth = i == 0 ? .065f : .09f;
            line.startColor = i == 0 ? new Color(1f,.78f,.28f) : new Color(.1f,.9f,1f,0);
            line.endColor = i == 0 ? line.startColor : new Color(.6f,1f,1f);
            for (int j = 0; j < line.positionCount; j++)
            {
                float t = j / 64f;
                float angle = (i == 0 ? t : i / 3f + .55f * t) * 2f * Mathf.PI;
                float radius = i == 0 ? 1f : .48f + .46f * t;
                line.SetPosition(j, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (won || !Unlocked || Time.timeScale <= 0f) return;
        var player = other.GetComponentInParent<PlayerHealth>();
        if (!player || player.IsDead) return;

        won = true;
        var game = GameManager.Instance;
        game.WinFinalLevel();
        var background = winPanel.GetComponent<Image>();
        var art = AddImage("You Won", .1f, .19f, .9f, .97f);
        art.sprite = background.sprite;
        art.preserveAspect = true;
        background.sprite = null;
        background.color = new Color(.01f,.055f,.1f,.86f);

        var menu = AddImage("Menu", .35f, .14f, .65f, .25f);
        menu.color = new Color(1f,.83f,.36f);
        var button = menu.gameObject.AddComponent<Button>();
        button.targetGraphic = menu;
        button.onClick.AddListener(game.LoadMainMenu);
        var text = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        text.transform.SetParent(menu.transform, false);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = text.rectTransform.offsetMax = Vector2.zero;
        GameLanguageMenu.ApplyFont(text);
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMax = 48;
        text.color = new Color(.02f,.14f,.19f);
        text.raycastTarget = false;
        string code = LocalizationSettings.SelectedLocale?.Identifier.Code;
        text.text = code == "kk" ? "Мәзір" : code == "ru" ? "Меню" : "Menu";
        winPanel.transform.SetAsLastSibling();
        winPanel.SetActive(true);
    }

    private Image AddImage(string name, float left, float bottom, float right, float top)
    {
        var image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
        var rect = image.rectTransform;
        rect.SetParent(winPanel.transform, false);
        rect.anchorMin = new Vector2(left, bottom);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return image;
    }
}
