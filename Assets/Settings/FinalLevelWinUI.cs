using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalLevelWinUI : MonoBehaviour
{
    [Header("Панель победы")]
    [SerializeField] private GameObject winPanel;

    [Header("Условие победы")]
    [SerializeField] private int requiredScrolls = 9;
    [SerializeField] private float showDelay = 0.25f;

    [Header("Опционально: главное меню")]
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";
    [SerializeField] private bool pauseGameOnWin = false;

    private bool hasShownWinPanel = false;

    private void Awake()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (hasShownWinPanel) return;

        int collected = GetCurrentScrollCount();
        if (collected >= requiredScrolls)
        {
            hasShownWinPanel = true;
            StartCoroutine(ShowWinPanelRoutine());
        }
    }

    private IEnumerator ShowWinPanelRoutine()
    {
        if (showDelay > 0f)
        {
            yield return new WaitForSeconds(showDelay);
        }

        AudioManager.Instance?.PlayWin();

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (pauseGameOnWin)
        {
            Time.timeScale = 0f;
        }
    }

    // Можно привязать к кнопке "Main Menu" на панели победы
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private int GetCurrentScrollCount()
    {
        if (LevelManager.Instance != null)
        {
            int fromLevelManager = TryReadScrollsFromObject(LevelManager.Instance);
            if (fromLevelManager >= 0) return fromLevelManager;
        }

        if (GameManager.Instance != null)
        {
            int fromGameManager = TryReadScrollsFromObject(GameManager.Instance);
            if (fromGameManager >= 0) return fromGameManager;
        }

        return 0;
    }

    private int TryReadScrollsFromObject(object target)
    {
        if (target == null) return -1;
        System.Type type = target.GetType();
        BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        string[] candidateNames =
        {
            "CollectedScrolls", "collectedScrolls",
            "ScrollsCollected", "scrollsCollected",
            "ScrollCount", "scrollCount",
            "Score", "score"
        };

        foreach (string name in candidateNames)
        {
            PropertyInfo prop = type.GetProperty(name, flags);
            if (prop != null && prop.PropertyType == typeof(int))
            {
                return (int)prop.GetValue(target);
            }

            FieldInfo field = type.GetField(name, flags);
            if (field != null && field.FieldType == typeof(int))
            {
                return (int)field.GetValue(target);
            }
        }

        return -1;
    }
}