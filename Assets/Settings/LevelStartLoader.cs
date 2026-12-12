using UnityEngine;

public class LevelStartLoader : MonoBehaviour
{
    [Header("Персонаж")]
    [SerializeField] private Transform player;

    [Header("Точки старта уровней")]
    [SerializeField] private Transform level1Start;
    [SerializeField] private Transform level2Start;
    [SerializeField] private Transform level3Start;

    private void Start()
    {
        SaveSystem saveSystem = SaveSystem.EnsureExists();
        int selectedLevel = saveSystem.Data != null ? saveSystem.Data.selectedLevel : 1;
        Transform targetStart = GetStartPoint(selectedLevel);

        if (player == null || targetStart == null) return;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        player.SetPositionAndRotation(targetStart.position, targetStart.rotation);

        if (cc != null) cc.enabled = true;
    }

    private Transform GetStartPoint(int levelNumber)
    {
        switch (levelNumber)
        {
            case 2: return level2Start != null ? level2Start : level1Start;
            case 3: return level3Start != null ? level3Start : level1Start;
            default: return level1Start;
        }
    }
}
