using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public sealed class ExtraLifeAdButton : MonoBehaviour
{
    private Button watch;
    private TMP_Text title;
    private TMP_Text status;
    private PlayerHealth player;

    public static GameObject Create(Transform parent, GameManager game)
    {
        var panel = Area("DefeatPanel", parent, 0, 0, 1, 1);
        panel.gameObject.SetActive(false);
        panel.gameObject.AddComponent<Image>().color = new Color(.01f, .06f, .11f, .83f);
        var view = panel.gameObject.AddComponent<ExtraLifeAdButton>();
        var card = Area("Actions", panel, .24f, .2f, .76f, .8f);
        view.title = Label(Area("Title", card, 0, .78f, 1, 1), "", 68);
        view.watch = ActionButton(Area("ExtraLife", card, .04f, .46f, .96f, .69f),
            Text("Жарнама көру  +1 жан", "Смотреть рекламу  +1 жизнь", "Watch ad  +1 life"), true);
        view.watch.onClick.AddListener(view.OnClickWatchAdForLife);
        view.status = Label(Area("Availability", card, 0, .3f, 1, .44f), "", 30);
        ActionButton(Area("Restart", card, .04f, .02f, .49f, .23f),
            Text("Қайта бастау", "Заново", "Restart")).onClick.AddListener(game.RestartGame);
        ActionButton(Area("Menu", card, .51f, .02f, .96f, .23f),
            Text("Мәзір", "Меню", "Menu")).onClick.AddListener(game.LoadMainMenu);
        return panel.gameObject;
    }

    private static string Text(string kk, string ru, string en)
    {
        string code = LocalizationSettings.SelectedLocale?.Identifier.Code;
        return code == "kk" ? kk : code == "ru" ? ru : en;
    }

    private static RectTransform Area(string name, Transform parent, float x, float y, float right, float top)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(x, y);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static TMP_Text Label(RectTransform rect, string text, float size)
    {
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        GameLanguageMenu.ApplyFont(label);
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 10;
        label.fontSizeMax = size;
        label.fontStyle = FontStyles.Bold;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }

    private static Button ActionButton(RectTransform rect, string text, bool primary = false)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.color = primary ? new Color(1, .84f, .35f) : new Color(.03f, .29f, .35f);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var label = Label(Area("Label", rect, .04f, .08f, .96f, .92f), text, primary ? 46 : 38);
        if (primary) label.color = new Color(.02f, .15f, .2f);
        return button;
    }

    private void OnEnable()
    {
        // The same panel is reused when a portal changes levels without a scene reload.
        bool finalLevel = LevelManager.Instance != null && LevelManager.Instance.CurrentLevelNumber == 3;
        title.text = finalLevel ? "GAME OVER" : Text("Жан қалмады", "Жизни закончились", "Out of lives");
        title.color = finalLevel ? new Color(1f, .83f, .36f) : Color.white;
        player = FindFirstObjectByType<PlayerHealth>();
        if (AdsManager.Instance != null)
            AdsManager.Instance.OnRewardedAvailabilityChanged += RefreshButtonState;
        RefreshButtonState();
    }

    private void OnDisable()
    {
        if (AdsManager.Instance != null)
            AdsManager.Instance.OnRewardedAvailabilityChanged -= RefreshButtonState;
    }

    private void RefreshButtonState()
    {
        watch.interactable = player && player.IsDead && AdsManager.Instance != null && AdsManager.Instance.IsRewardedReady;
        status.text = watch.interactable ? "" :
            Text("Жарнама әзірге қолжетімсіз", "Реклама пока недоступна", "Ad currently unavailable");
    }

    private void OnClickWatchAdForLife()
    {
        if (!watch.interactable || !player || !player.IsDead || !AdsManager.Instance) return;
        watch.interactable = false;
        AdsManager.Instance.ShowRewardedForExtraLife(() =>
        {
            if (this && isActiveAndEnabled && player && player.IsDead)
                player.GrantExtraLifeFromAd();
        });
    }
}
