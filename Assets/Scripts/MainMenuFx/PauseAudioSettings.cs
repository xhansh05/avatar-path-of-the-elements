using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

// Built under the existing pause panel so scene reloads and all levels share the same controls.
public sealed class PauseAudioSettings : MonoBehaviour
{
    private Slider musicSlider, effectsSlider;
    private TMP_Text musicLabel, effectsLabel, musicToggleLabel, effectsToggleLabel;
    private static readonly Color Gold = new Color(1f, 0.85f, 0.35f);
    private static readonly Color Navy = new Color(0.025f, 0.17f, 0.23f, 0.97f);

    public static void Install(GameObject panel)
    {
        if (panel == null || panel.GetComponentInChildren<PauseAudioSettings>(true) != null) return;
        // Keep the existing callbacks, but make room below the three navigation buttons.
        foreach (var button in panel.GetComponentsInChildren<Button>(true))
        {
            var rect = button.GetComponent<RectTransform>();
            rect.anchoredPosition += new Vector2(0, 160);
        }
        var host = new GameObject("Pause Audio Settings", typeof(RectTransform), typeof(Image));
        host.SetActive(false);
        host.transform.SetParent(panel.transform, false);
        var root = host.GetComponent<RectTransform>();
        root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
        root.anchoredPosition = new Vector2(0, -210);
        root.sizeDelta = new Vector2(650, 270);
        host.GetComponent<Image>().color = Navy;
        var outline = host.AddComponent<Outline>();
        outline.effectColor = new Color(0.8f, 0.62f, 0.25f, 0.8f);
        outline.effectDistance = new Vector2(2, -2);
        var settings = host.AddComponent<PauseAudioSettings>();
        settings.Build();
        host.SetActive(true);
    }

    private void Build()
    {
        musicLabel = Text("Music Label", transform, new Vector2(-120, 92), new Vector2(350, 44));
        effectsLabel = Text("Effects Label", transform, new Vector2(-120, -38), new Vector2(350, 44));
        musicSlider = MakeSlider("Music Volume", 40);
        effectsSlider = MakeSlider("Effects Volume", -90);
        MakeButton("Toggle Music", 92, out musicToggleLabel).onClick.AddListener(() => Toggle(true));
        MakeButton("Toggle Effects", -38, out effectsToggleLabel).onClick.AddListener(() => Toggle(false));
        musicSlider.onValueChanged.AddListener(value => SetVolume(true, value));
        effectsSlider.onValueChanged.AddListener(value => SetVolume(false, value));
    }

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += LocaleChanged;
        Refresh();
    }
    private void OnDisable() { LocalizationSettings.SelectedLocaleChanged -= LocaleChanged; }
    private void LocaleChanged(Locale locale) { Refresh(); }

    private void Refresh()
    {
        if (musicSlider == null) return;
        float music = PlayerPrefs.GetFloat("music_volume", 0.8f);
        float effects = PlayerPrefs.GetFloat("Audio_SfxVol", 0.8f);
        musicSlider.SetValueWithoutNotify(music);
        effectsSlider.SetValueWithoutNotify(effects);
        string code = LocalizationSettings.SelectedLocale != null ? LocalizationSettings.SelectedLocale.Identifier.Code : "en";
        musicLabel.text = (code == "kk" ? "Музыка" : code == "ru" ? "Музыка" : "Music") + "  " + Mathf.RoundToInt(music * 100) + "%";
        effectsLabel.text = (code == "kk" ? "Дыбыс әсерлері" : code == "ru" ? "Звуки" : "Sound effects") + "  " + Mathf.RoundToInt(effects * 100) + "%";
        string on = code == "kk" ? "ҚОСУЛЫ" : code == "ru" ? "ВКЛ" : "ON";
        string off = code == "kk" ? "ӨШІРУЛІ" : code == "ru" ? "ВЫКЛ" : "OFF";
        musicToggleLabel.text = PlayerPrefs.GetInt("music_muted", 0) == 1 ? off : on;
        effectsToggleLabel.text = PlayerPrefs.GetInt("sfx_muted", 0) == 1 ? off : on;
    }

    private void SetVolume(bool music, float value)
    {
        string key = music ? "music_volume" : "Audio_SfxVol";
        PlayerPrefs.SetFloat(key, value);
        if (value > 0.001f) PlayerPrefs.SetInt(music ? "music_muted" : "sfx_muted", 0);
        if (!music && AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
        PlayerPrefs.Save();
        Refresh();
    }

    private void Toggle(bool music)
    {
        string key = music ? "music_muted" : "sfx_muted";
        bool muted = PlayerPrefs.GetInt(key, 0) != 1;
        PlayerPrefs.SetInt(key, muted ? 1 : 0);
        string volumeKey = music ? "music_volume" : "Audio_SfxVol";
        if (!muted && PlayerPrefs.GetFloat(volumeKey, 0.8f) <= 0.001f) PlayerPrefs.SetFloat(volumeKey, 0.8f);
        if (!music && AudioManager.Instance != null) AudioManager.Instance.SetSfxMuted(muted);
        PlayerPrefs.Save();
        Refresh();
    }

    private Slider MakeSlider(string name, float y)
    {
        var root = Box(name, transform, new Vector2(0, y), new Vector2(570, 48), Color.clear);
        var track = Box("Track", root.transform, Vector2.zero, new Vector2(570, 12), new Color(0.12f, 0.32f, 0.38f));
        track.GetComponent<Image>().raycastTarget = false;
        var area = new GameObject("Fill Area", typeof(RectTransform)).GetComponent<RectTransform>();
        area.SetParent(root.transform, false);
        area.anchorMin = Vector2.zero; area.anchorMax = Vector2.one;
        area.offsetMin = new Vector2(12, 18); area.offsetMax = new Vector2(-12, -18);
        var fill = Box("Fill", area, Vector2.zero, Vector2.zero, Gold).GetComponent<RectTransform>();
        fill.GetComponent<Image>().raycastTarget = false;
        var handleArea = new GameObject("Handle Area", typeof(RectTransform)).GetComponent<RectTransform>();
        handleArea.SetParent(root.transform, false);
        handleArea.anchorMin = Vector2.zero; handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = new Vector2(12, 0); handleArea.offsetMax = new Vector2(-12, 0);
        var handle = Box("Handle", handleArea, Vector2.zero, new Vector2(32, 44), Gold).GetComponent<RectTransform>();
        var slider = root.AddComponent<Slider>();
        slider.fillRect = fill; slider.handleRect = handle;
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.minValue = 0; slider.maxValue = 1;
        slider.direction = Slider.Direction.LeftToRight;
        // Slider stretches the handle vertically; subtract padding instead of adding its height.
        handle.sizeDelta = new Vector2(32, -4);
        return slider;
    }

    private Button MakeButton(string name, float y, out TMP_Text label)
    {
        var root = Box(name, transform, new Vector2(213, y), new Vector2(150, 48), new Color(0.04f, 0.34f, 0.44f));
        var button = root.AddComponent<Button>();
        button.targetGraphic = root.GetComponent<Image>();
        label = Text("Label", root.transform, Vector2.zero, new Vector2(140, 46));
        return button;
    }

    private static GameObject Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position; rect.sizeDelta = size;
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static TMP_Text Text(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position; rect.sizeDelta = size;
        var label = go.AddComponent<TextMeshProUGUI>();
        GameLanguageMenu.ApplyFont(label);
        label.fontSize = 28; label.fontStyle = FontStyles.Bold;
        label.enableAutoSizing = true; label.fontSizeMin = 18; label.fontSizeMax = 28;
        label.alignment = TextAlignmentOptions.Midline;
        label.color = Gold; label.raycastTarget = false;
        return label;
    }
}
