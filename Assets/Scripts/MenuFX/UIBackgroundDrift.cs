using UnityEngine;

// Фон суретін өте баяу үлкейтіп-жылжытады (кинодағыдай). Шеттері көрінбейді.
[RequireComponent(typeof(RectTransform))]
public class UIBackgroundDrift : MonoBehaviour
{
    [Tooltip("0.04 = 4% үлкейту")]
    public float zoom = 0.04f;
    public Vector2 pan = new Vector2(20f, 8f);
    [Tooltip("Бір толық айналым (сек)")]
    public float cycleSeconds = 24f;

    RectTransform rt; Vector2 basePos; Vector3 baseScale;

    void Awake() { rt = (RectTransform)transform; }
    void OnEnable() { basePos = rt.anchoredPosition; baseScale = rt.localScale; }
    void OnDisable() { rt.anchoredPosition = basePos; rt.localScale = baseScale; }

    void Update()
    {
        float k = 0.5f - 0.5f * Mathf.Cos(Time.unscaledTime * 6.2832f / Mathf.Max(1f, cycleSeconds));
        rt.localScale = baseScale * (1f + zoom * (1f + k));
        rt.anchoredPosition = basePos + pan * (k * 2f - 1f);
    }
}
