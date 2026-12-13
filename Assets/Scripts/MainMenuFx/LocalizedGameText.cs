using TMPro;
using UnityEngine;
using UnityEngine.Localization;

[RequireComponent(typeof(TMP_Text))]
public sealed class LocalizedGameText : MonoBehaviour
{
    [SerializeField] private string key;
    [SerializeField] private bool appendNumber;
    private int number;
    private TMP_Text label;
    private string translated = "";
    private LocalizedString localized;

    private void OnEnable()
    {
        label = GetComponent<TMP_Text>();
        // Арнайы шрифт қойылған мәтінді (мысалы, мәзір батырмаларындағы Lora) өзгертпейміз.
        if (label.font == null || label.font == TMP_Settings.defaultFontAsset || label.font.name.StartsWith("LiberationSans"))
            GameLanguageMenu.ApplyFont(label);
        label.enableAutoSizing = true;
        label.fontSizeMin = 12;
        label.fontSizeMax = Mathf.Max(12, label.fontSize);
        localized = new LocalizedString("New Table", key);
        localized.StringChanged += OnTranslation;
    }

    private void OnDisable()
    {
        if (localized != null) localized.StringChanged -= OnTranslation;
    }

    private void OnTranslation(string value)
    {
        translated = value;
        UpdateLabel();
    }

    public void SetKey(string value)
    {
        key = value;
        if (localized != null)
        {
            localized.TableEntryReference = key;
            localized.RefreshString();
        }
    }

    public void SetNumber(int value) { number = value; UpdateLabel(); }
    private void UpdateLabel()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        label.text = appendNumber ? translated + number : translated;
    }
}
