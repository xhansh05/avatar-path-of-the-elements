using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectMenu : MonoBehaviour
{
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

        RefreshLevelButtons();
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
        SaveSystem saveSystem = SaveSystem.EnsureExists();
        if (!saveSystem.TrySelectLevel(levelNumber))
        {
            Debug.LogWarning($"Level {levelNumber} is locked or invalid.");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    private void RefreshLevelButtons()
    {
        SaveSystem saveSystem = SaveSystem.EnsureExists();
        SetLevelButtonState("Level1_Button", 1, saveSystem);
        SetLevelButtonState("Level2_Button", 2, saveSystem);
        SetLevelButtonState("Level3_Button", 3, saveSystem);
    }

    private void SetLevelButtonState(string buttonName, int levelNumber, SaveSystem saveSystem)
    {
        Button[] buttons = Resources.FindObjectsOfTypeAll<Button>();
        foreach (Button button in buttons)
        {
            if (button.gameObject.scene.IsValid() && button.gameObject.name == buttonName)
            {
                button.interactable = saveSystem.IsLevelUnlocked(levelNumber);
            }
        }
    }
}
