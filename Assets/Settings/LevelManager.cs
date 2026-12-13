using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private LevelData[] levels;
    [SerializeField] private Transform playerTransform;

    private LevelData currentLevelData;
    private int collectedInLevel = 0;

    public int CurrentLevelNumber => currentLevelData != null ? currentLevelData.levelNumber : 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        SaveSystem saveSystem = SaveSystem.EnsureExists();
        int selectedLevelNumber = saveSystem.Data != null ? saveSystem.Data.selectedLevel : 1;
        LoadLevelDataByNumber(selectedLevelNumber);
    }

    public void LoadLevelDataByNumber(int levelNumber)
    {
        if (levels == null || levels.Length == 0) return;

        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] != null && levels[i].levelNumber == levelNumber)
            {
                LoadLevelData(i);
                return;
            }
        }

        LoadLevelData(0);
    }

    public void LoadLevelData(int index)
    {
        if (levels == null || levels.Length == 0) return;

        index = Mathf.Clamp(index, 0, levels.Length - 1);
        int previousLevel = CurrentLevelNumber;
        currentLevelData = levels[index];
        if (previousLevel == 1 && CurrentLevelNumber == 2)
            AdsManager.Instance?.ShowLevelTransitionBanner();
        else if (previousLevel == 2)
            AdsManager.Instance?.DestroyBanner();
        collectedInLevel = 0;

        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.Data.selectedLevel = currentLevelData.levelNumber;
            SaveSystem.Instance.Save();
        }

        if (playerTransform != null && currentLevelData.spawnPosition != Vector3.zero)
        {
            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            playerTransform.position = currentLevelData.spawnPosition;
            if (cc != null) cc.enabled = true;
        }
    }

    public void RegisterScrollCollected(int amount)
    {
        collectedInLevel += amount;

        if (currentLevelData != null && collectedInLevel >= currentLevelData.scrollsToComplete)
        {
            if (SaveSystem.Instance != null && levels != null && currentLevelData.levelNumber < levels.Length)
            {
                SaveSystem.Instance.UnlockLevel(currentLevelData.levelNumber + 1);
            }
        }
    }

    public int GetCollectedScrolls()
    {
        return collectedInLevel;
    }

    public int GetRequiredScrolls()
    {
        if (currentLevelData != null && currentLevelData.scrollsToComplete > 0)
        {
            return currentLevelData.scrollsToComplete;
        }
        return 3;
    }
}
