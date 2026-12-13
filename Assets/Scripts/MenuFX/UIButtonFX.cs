using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Батырма: кезекпен ұшып кіру, жайлап "тыныс алу", басқанда кішірею.
// Бір объектіге UIFloat-пен бірге қоспа (екеуі де өлшемді өзгертеді).
[RequireComponent(typeof(RectTransform))]
public class UIButtonFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Ұшып кіру")]
    public bool playIntro = true;
    public float introDelay = 0.2f;
    [Tooltip("Әр келесі батырма сәл кешірек кіреді")]
    public bool autoStagger = true;
    public float introDuration = 0.6f;
    public Vector2 introOffset = new Vector2(-400f, 0f);

    [Header("Тыныс алу")]
    public float breatheAmount = 0.015f;
    public float breatheSpeed = 0.5f;

    [Header("Үстінен өту / басу")]
    public float hoverScale = 1.06f;
    public float pressScale = 0.92f;
    public float reactSpeed = 14f;

    [Header("Жарқырау суреті (міндетті емес)")]
    public Graphic glow;
    public float glowMin = 0.2f, glowMax = 0.8f, glowSpeed = 0.7f;

    RectTransform rt; CanvasGroup cg;
    Vector2 basePos; Vector3 baseScale;
    float t0, react = 1f, phase, delay;
    bool hover, down, started;

    void Awake()
    {
        rt = (RectTransform)transform;
        cg = GetComponent<CanvasGroup>();
        if (!cg) cg = gameObject.AddComponent<CanvasGroup>();
        baseScale = rt.localScale;
        phase = Random.value * 6.2832f;
        if (playIntro) cg.alpha = 0f;
    }

    void Start()
    {
        Canvas.ForceUpdateCanvases();
        basePos = rt.anchoredPosition;
        delay = introDelay + (autoStagger ? transform.GetSiblingIndex() * 0.1f : 0f);
        t0 = Time.unscaledTime;
        started = true;
    }

    void OnEnable() { if (started) { t0 = Time.unscaledTime; if (playIntro) cg.alpha = 0f; } }

    void OnDisable()
    {
        if (started) { rt.anchoredPosition = basePos; rt.localScale = baseScale; }
        hover = down = false; react = 1f;
    }

    void Update()
    {
        if (!started) return;
        float now = Time.unscaledTime;

        float k = 1f;
        if (playIntro)
        {
            float x = Mathf.Clamp01((now - t0 - delay) / introDuration);
            k = EaseOutBack(x);
            cg.alpha = Mathf.Clamp01(x * 2f);
        }
        rt.anchoredPosition = basePos + introOffset * (1f - k);

        float target = down ? pressScale : (hover ? hoverScale : 1f);
        react = Mathf.Lerp(react, target, 1f - Mathf.Exp(-reactSpeed * Time.unscaledDeltaTime));
        float breathe = 1f + Mathf.Sin(now * breatheSpeed * 6.2832f + phase) * breatheAmount;
        rt.localScale = baseScale * (react * breathe);

        if (glow)
        {
            Color c = glow.color;
            c.a = Mathf.Lerp(glowMin, glowMax, 0.5f + 0.5f * Mathf.Sin(now * glowSpeed * 6.2832f + phase));
            glow.color = c;
        }
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }

    public void OnPointerEnter(PointerEventData e) { hover = true; }
    public void OnPointerExit(PointerEventData e) { hover = false; down = false; }
    public void OnPointerDown(PointerEventData e) { down = true; }
    public void OnPointerUp(PointerEventData e) { down = false; }
}
