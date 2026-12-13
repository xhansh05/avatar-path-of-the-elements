using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject defeatPanel;

    [Header("UI Счета")]
    [SerializeField] private TextMeshProUGUI scoreText;
    private int score = 0;

    public int Score => score;

    private bool isPaused = false;
    private bool gameOver;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // На старте уровня баннер всегда убираем, чтобы не закрывал HUD и управление
        AdsManager.Instance?.DestroyBanner();
        if (defeatPanel != null) defeatPanel.SetActive(false);
        UpdateScoreText();
        PauseAudioSettings.Install(pausePanel);
    }

    void Update()
    {
        if (!gameOver && Input.GetKeyDown(KeyCode.Escape))
        {
            if (defeatPanel != null && defeatPanel.activeSelf) return;

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            var localized = scoreText.GetComponent<LocalizedGameText>();
            if (localized != null) localized.SetNumber(score);
            else scoreText.text = "SCORE:" + score;
        }
    }

    public void PauseGame()
    {
        if (gameOver) return;
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowDefeatPanel()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevelNumber == 3)
        {
            ShowGameOver();
            return;
        }
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void HideDefeatPanelAndResume()
    {
        if (defeatPanel != null) defeatPanel.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
    }

    private void ShowGameOver()
    {
        if (gameOver) return;
        gameOver = true;
        pausePanel.SetActive(false);
        Time.timeScale = 0f;

        var panel = Area("GameOver", pausePanel.transform.parent, 0, 0, 1, 1);
        panel.gameObject.AddComponent<Image>().color = new Color(.015f, .055f, .09f, .86f);
        var gold = new Color(1f, .83f, .36f);
        var language = LocalizationSettings.SelectedLocale?.Identifier.Code;
        string Local(string kk, string ru, string en) => language == "kk" ? kk : language == "ru" ? ru : en;

        Label(Area("Title", panel, .15f, .53f, .85f, .72f),
            "GAME OVER", 144, gold);
        Label(Area("Result", panel, .15f, .43f, .85f, .52f),
            Local("Жан қалмады", "Жизни закончились", "Out of lives"), 54, Color.white);
        AddButton(Area("Retry", panel, .26f, .24f, .49f, .36f),
            Local("Қайта бастау", "Заново", "Restart"), gold, RestartGame);
        AddButton(Area("MainMenu", panel, .51f, .24f, .74f, .36f),
            Local("Мәзір", "Меню", "Menu"), Color.white, LoadMainMenu);
    }

    private static RectTransform Area(string name, Transform parent, float left, float bottom, float right, float top)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(left, bottom);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static void Label(RectTransform rect, string text, float size, Color color)
    {
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        GameLanguageMenu.ApplyFont(label);
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = FontStyles.Bold;
        label.enableAutoSizing = true;
        label.fontSizeMin = 10;
        label.fontSizeMax = size;
        label.color = color;
        label.raycastTarget = false;
        label.text = text;
    }

    private static void AddButton(RectTransform rect, string title, Color color, UnityEngine.Events.UnityAction action)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        Label(Area("Label", rect, .06f, .1f, .94f, .9f), title, 44, new Color(.02f, .14f, .19f));
    }

    public void RestartGame()
    {
        AdsManager.Instance?.DestroyBanner();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        AdsManager.Instance?.DestroyBanner();
        Time.timeScale = 1f;
        // Показываем Interstitial на естественной паузе при возврате в меню (учитывая интервал >= 180 сек)
        AdsManager.Instance?.ShowInterstitialOnBreak();
        SceneManager.LoadScene("MainMenuScene");
    }
}
