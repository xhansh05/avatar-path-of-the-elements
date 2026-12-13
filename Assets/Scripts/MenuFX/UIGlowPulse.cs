using UnityEngine;
using UnityEngine.UI;

// Суреттің мөлдірлігін жайлап өзгертеді: тақырып жарқылы, стихия белгілері, от жарығы.
[RequireComponent(typeof(Graphic))]
public class UIGlowPulse : MonoBehaviour
{
    [Range(0f, 1f)] public float minAlpha = 0.35f;
    [Range(0f, 1f)] public float maxAlpha = 1f;
    [Tooltip("Секундына неше рет")]
    public float speed = 0.5f;
    public bool randomPhase = true;

    Graphic g; float phase;

    void Awake() { g = GetComponent<Graphic>(); phase = randomPhase ? Random.value * 10f : 0f; }

    void Update()
    {
        float k = 0.5f + 0.5f * Mathf.Sin((Time.unscaledTime + phase) * speed * 6.2832f);
        Color c = g.color; c.a = Mathf.Lerp(minAlpha, maxAlpha, k); g.color = c;
    }
}
