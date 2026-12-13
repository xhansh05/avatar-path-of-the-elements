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
        Transform parent = safeArea != null ? safeArea : canvas.transform;
        var existing = parent.Find("Language Selector");
        if (existing != null) { dropdown = existing.GetComponent<TMP_Dropdown>(); SyncDropdown(); return; }
        var menu = TMP_DefaultControls.CreateDropdown(new TMP_DefaultControls.Resources());
        menu.name = "Language Selector";
        menu.transform.SetParent(parent, false);
        var rect = menu.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-24, -24);
        rect.sizeDelta = new Vector2(270, 60);
        dropdown = menu.GetComponent<TMP_Dropdown>();
        dropdown.ClearOptions();
        dropdown.AddOptions(new System.Collections.Generic.List<string> { "Қазақша", "Русский", "English" });
        foreach (var text in menu.GetComponentsInChildren<TMP_Text>(true))
        {
            ApplyFont(text);
            text.fontSize = 24;
            text.color = new Color(0.08f, 0.15f, 0.2f);
        }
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
}
