using UnityEngine;

/// <summary>
/// Әлсіз Android құрылғыларда кейбір эффектілерді өшіреді.
/// Кейіпкер, фон және жел ағындары әрқашан қалады.
/// </summary>
public class MainMenuFxQuality : MonoBehaviour
{
    [Tooltip("Әлсіз құрылғыда өшірілетін эффектілер (мысалы: Sparks, CloudsSky).")]
    [SerializeField] private GameObject[] optionalEffects;

    [Tooltip("Жедел жады осыдан аз болса (МБ), құрылғы әлсіз деп саналады.")]
    [SerializeField] private int lowEndMemoryMB = 3000;

    private void Awake()
    {
        bool lowEnd = SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize < lowEndMemoryMB;
        lowEnd |= SystemInfo.graphicsShaderLevel < 35;

        if (!lowEnd || optionalEffects == null) return;

        foreach (GameObject fx in optionalEffects)
        {
            if (fx != null) fx.SetActive(false);
        }
    }
}
