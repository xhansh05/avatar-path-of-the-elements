using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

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
    private bool hasWon;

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
        if (Input.GetKeyDown(KeyCode.Escape))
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
        if (hasWon || (defeatPanel != null && defeatPanel.activeSelf)) return;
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

    public void WinFinalLevel()
    {
        hasWon = true;
        JuiceController.Instance?.SetPaused(true);
        Time.timeScale = 0f;
        AudioManager.Instance?.PlayWin();
    }

    public void ShowDefeatPanel()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (defeatPanel == null)
            defeatPanel = ExtraLifeAdButton.Create(pausePanel.transform.parent, this);
        defeatPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void HideDefeatPanelAndResume()
    {
        if (defeatPanel != null) defeatPanel.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        AdsManager.Instance?.DestroyBanner();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        if (hasWon) JuiceController.Instance?.SetPaused(false);
        AdsManager.Instance?.DestroyBanner();
        Time.timeScale = 1f;
        // Показываем Interstitial на естественной паузе при возврате в меню (учитывая интервал >= 180 сек)
        AdsManager.Instance?.ShowInterstitialOnBreak();
        SceneManager.LoadScene("MainMenuScene");
    }
}
