using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectMenu : MonoBehaviour
{
    public const string SelectedLevelKey = "SelectedLevel";

    [Header("Панель выбора уровней")]
    [SerializeField] private GameObject levelsPanel;

    [Header("Название игровой сцены")]
    [SerializeField] private string gameSceneName = "GameScene";

    private void Start()
    {
        if (levelsPanel != null)
        {
            levelsPanel.SetActive(false);
        }
    }

    // Привяжи к кнопке LEVELS в главном меню
    public void OpenLevelsPanel()
    {
        if (levelsPanel != null)
        {
            levelsPanel.SetActive(true);
        }
    }

    // Привяжи к кнопке Back внутри LevelsPanel
    public void CloseLevelsPanel()
    {
        if (levelsPanel != null)
        {
            levelsPanel.SetActive(false);
        }
    }

    // Привяжи к кнопкам уровней:
    // Play_Button -> SelectLevel(1)
    // Level1_Button -> SelectLevel(1)
    // Level2_Button -> SelectLevel(2)
    // Level3_Button -> SelectLevel(3)
    public void SelectLevel(int levelNumber)
    {
        Time.timeScale = 1f;
        PlayerPrefs.SetInt(SelectedLevelKey, levelNumber);
        PlayerPrefs.Save();
        SceneManager.LoadScene(gameSceneName);
    }
}