using UnityEngine;

// Қалқу, тербелу, айналу, "тыныс алу". Тақырыпқа, шиыршыққа (scroll), стихия белгілеріне, жарық сақиналарына.
[RequireComponent(typeof(RectTransform))]
public class UIFloat : MonoBehaviour
{
    [Header("Жоғары-төмен қалқу")]
    public float floatAmplitude = 8f;
    [Tooltip("Секундына неше рет")]
    public float floatSpeed = 0.3f;

    [Header("Тербелу (градус)")]
    public float swayAngle = 0f;
    public float swaySpeed = 0.25f;

    [Header("Тұрақты айналу (градус/сек)")]
    public float spinSpeed = 0f;

    [Header("Тыныс алу (0.03 = 3%)")]
    public float pulseAmount = 0f;
    public float pulseSpeed = 0.5f;

    public bool randomPhase = true;

    RectTransform rt; Vector2 basePos; Vector3 baseScale; float baseRot, phase, spin;

    void Awake() { rt = (RectTransform)transform; }

    void OnEnable()
    {
        basePos = rt.anchoredPosition; baseScale = rt.localScale; baseRot = rt.localEulerAngles.z;
        phase = randomPhase ? Random.value * 10f : 0f; spin = 0f;
    }

    void OnDisable()
    {
        rt.anchoredPosition = basePos; rt.localScale = baseScale;
        rt.localRotation = Quaternion.Euler(0f, 0f, baseRot);
    }

    void Update()
    {
        const float TAU = 6.2832f;
        float t = Time.unscaledTime + phase;
        rt.anchoredPosition = basePos + new Vector2(0f, Mathf.Sin(t * floatSpeed * TAU) * floatAmplitude);
        spin += spinSpeed * Time.unscaledDeltaTime;
        rt.localRotation = Quaternion.Euler(0f, 0f, baseRot + spin + Mathf.Sin(t * swaySpeed * TAU) * swayAngle);
        rt.localScale = baseScale * (1f + Mathf.Sin(t * pulseSpeed * TAU) * pulseAmount);
    }
}
