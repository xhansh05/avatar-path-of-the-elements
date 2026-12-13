using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Uses the project's existing Unity Localization tables and locale assets.
public sealed class GameLanguageMenu : MonoBehaviour
{
    private const string PreferenceKey = "ui_language";
    private static TMP_FontAsset multilingualFont;
    private static GameLanguageMenu instance;
    private TMP_Dropdown dropdown;
    private readonly string[] codes = { "kk", "ru", "en" };

    public static void ApplyFont(TMP_Text label)
    {
        if (multilingualFont == null)
        {
            var font = Resources.Load<Font>("Localization/LiberationSans");
            if (font != null)
            {
                multilingualFont = TMP_FontAsset.CreateFontAsset(font);
                multilingualFont.name = "UI Cyrillic and Kazakh (Dynamic)";
                DontDestroyOnLoad(multilingualFont);
            }
        }
        if (multilingualFont != null) label.font = multilingualFont;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (instance != null) return;
        var host = new GameObject("Game Language Settings");
        DontDestroyOnLoad(host);
        instance = host.AddComponent<GameLanguageMenu>();
    }

    private IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;
        string saved = PlayerPrefs.GetString(PreferenceKey, "en");
        var locale = LocalizationSettings.AvailableLocales.GetLocale(saved);
        if (locale != null) LocalizationSettings.SelectedLocale = locale;
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        SceneManager.sceneLoaded += OnSceneLoaded;
        BuildMenu(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        if (instance == this) instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { BuildMenu(scene); }

    private void OnLocaleChanged(Locale locale)
    {
        if (locale == null) return;
        PlayerPrefs.SetString(PreferenceKey, locale.Identifier.Code);
        PlayerPrefs.Save();
        SyncDropdown();
    }

    private void BuildMenu(Scene scene)
    {
        dropdown = null;
        if (scene.name != "MainMenuScene") return;
        Canvas canvas = null;
        foreach (var root in scene.GetRootGameObjects())
        {
            canvas = root.GetComponentInChildren<Canvas>();
            if (canvas != null) break;
        }
        if (canvas == null) return;
        var safeArea = canvas.transform.Find("SafeArea");
        var settingsPanel = (safeArea != null ? safeArea : canvas.transform).Find("SettingsPanel");
        if (settingsPanel == null) return;
        Transform parent = settingsPanel;
        var existing = parent.Find("Language Selector");
        if (existing != null) { dropdown = existing.GetComponent<TMP_Dropdown>(); SyncDropdown(); return; }
        var menu = TMP_DefaultControls.CreateDropdown(new TMP_DefaultControls.Resources());
        menu.name = "Language Selector";
        menu.transform.SetParent(parent, false);
        var rect = menu.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, 140);
        rect.sizeDelta = new Vector2(350, 60);
        menu.GetComponent<Image>().color = new Color(0.025f, 0.25f, 0.36f, 1f);
        dropdown = menu.GetComponent<TMP_Dropdown>();
        dropdown.ClearOptions();
        dropdown.AddOptions(new System.Collections.Generic.List<string> { "Қазақша", "Русский", "English" });
        foreach (var text in menu.GetComponentsInChildren<TMP_Text>(true))
        {
            ApplyFont(text);
            text.fontSize = 24;
            text.color = new Color(0.08f, 0.15f, 0.2f);
        }
        dropdown.captionText.color = new Color(1f, 0.85f, 0.25f);
        dropdown.captionText.alignment = TextAlignmentOptions.Midline;
        StyleLanguageSelector(menu);

        var title = new GameObject("Language Label", typeof(RectTransform));
        title.SetActive(false);
        title.transform.SetParent(parent, false);
        var titleRect = title.GetComponent<RectTransform>();
        titleRect.anchorMin = titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0, 200);
        titleRect.sizeDelta = new Vector2(400, 50);
        var titleText = title.AddComponent<TextMeshProUGUI>();
        titleText.fontSize = 28;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = new Color(1f, 0.85f, 0.25f);
        titleText.raycastTarget = false;
        title.AddComponent<LocalizedGameText>().SetKey("language");
        title.SetActive(true);
        SyncDropdown();
        dropdown.onValueChanged.AddListener(index =>
        {
            var locale = LocalizationSettings.AvailableLocales.GetLocale(codes[index]);
            if (locale != null) LocalizationSettings.SelectedLocale = locale;
        });
    }

    private void SyncDropdown()
    {
        if (dropdown == null || LocalizationSettings.SelectedLocale == null) return;
        int index = System.Array.IndexOf(codes, LocalizationSettings.SelectedLocale.Identifier.Code);
        dropdown.SetValueWithoutNotify(index < 0 ? 2 : index);
        dropdown.RefreshShownValue();
    }

    private void StyleLanguageSelector(GameObject menu)
    {
        Color gold = new Color(1f, 0.83f, 0.3f);
        Color navy = new Color(0.025f, 0.12f, 0.19f);
        Color teal = new Color(0.035f, 0.27f, 0.36f);
        var border = menu.AddComponent<Outline>();
        border.effectColor = new Color(0.85f, 0.63f, 0.2f, 0.9f);
        border.effectDistance = new Vector2(1.5f, -1.5f);
        var colors = dropdown.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
        colors.pressedColor = new Color(0.7f, 0.85f, 0.9f);
        colors.selectedColor = Color.white;
        colors.fadeDuration = 0.12f;
        dropdown.colors = colors;
        dropdown.captionText.fontSize = 28;
        dropdown.captionText.fontStyle = FontStyles.Bold;

        // Replace the unassigned default arrow sprite (a white square).
        var arrow = menu.transform.Find("Arrow");
        arrow.GetComponent<Image>().enabled = false;
        var arrowObject = new GameObject("Gold Arrow", typeof(RectTransform));
        arrowObject.transform.SetParent(arrow, false);
        var arrowRect = arrowObject.GetComponent<RectTransform>();
        arrowRect.anchorMin = Vector2.zero;
        arrowRect.anchorMax = Vector2.one;
        arrowRect.offsetMin = arrowRect.offsetMax = Vector2.zero;
        var arrowLabel = arrowObject.AddComponent<TextMeshProUGUI>();
        ApplyFont(arrowLabel);
        arrowLabel.text = "\u25BC";
        arrowLabel.fontSize = 20;
        arrowLabel.color = gold;
        arrowLabel.alignment = TextAlignmentOptions.Center;
        arrowLabel.raycastTarget = false;
        arrow.GetComponent<RectTransform>().sizeDelta = new Vector2(28, 28);
        arrow.GetComponent<RectTransform>().anchoredPosition = new Vector2(-24, 0);

        var template = dropdown.template;
        template.sizeDelta = new Vector2(0, 200);
        template.anchoredPosition = new Vector2(0, -8);
        template.GetComponent<Image>().color = navy;
        var listBorder = template.gameObject.AddComponent<Outline>();
        listBorder.effectColor = new Color(gold.r, gold.g, gold.b, 0.75f);
        listBorder.effectDistance = new Vector2(1.5f, -1.5f);
        var shadow = template.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.55f);
        shadow.effectDistance = new Vector2(5, -7);
        var scroll = template.GetComponent<ScrollRect>();
        scroll.verticalScrollbar = null;
        var scrollbar = template.Find("Scrollbar");
        if (scrollbar != null) scrollbar.gameObject.SetActive(false);
        var viewport = template.Find("Viewport").GetComponent<RectTransform>();
        viewport.offsetMin = new Vector2(6, 6);
        viewport.offsetMax = new Vector2(-6, -6);
        var content = viewport.Find("Content").GetComponent<RectTransform>();
        content.sizeDelta = new Vector2(0, 64);
        var item = content.Find("Item").GetComponent<RectTransform>();
        item.sizeDelta = new Vector2(0, 56);
        var toggle = item.GetComponent<Toggle>();
        toggle.targetGraphic.color = Color.white;
        var rowColors = toggle.colors;
        rowColors.normalColor = navy;
        rowColors.highlightedColor = teal;
        rowColors.pressedColor = new Color(0.08f, 0.4f, 0.49f);
        rowColors.selectedColor = teal;
        rowColors.fadeDuration = 0.12f;
        toggle.colors = rowColors;
        var check = item.Find("Item Checkmark").GetComponent<RectTransform>();
        check.sizeDelta = new Vector2(8, 8);
        check.anchoredPosition = new Vector2(20, 0);
        check.localRotation = Quaternion.Euler(0, 0, 45);
        check.GetComponent<Image>().color = gold;
        dropdown.itemText.color = gold;
        dropdown.itemText.fontSize = 26;
        dropdown.itemText.fontStyle = FontStyles.Bold;
        dropdown.itemText.alignment = TextAlignmentOptions.Midline;
        dropdown.itemText.rectTransform.offsetMin = new Vector2(38, 4);
        dropdown.itemText.rectTransform.offsetMax = new Vector2(-20, -4);
    }
}
