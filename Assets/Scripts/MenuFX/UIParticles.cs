using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Жеңіл UI бөлшектері (ұшқын, жапырақ, жарқыл, тұман). Плагинсіз, Android-қа ыңғайлы.
// Бөлшектер осы объектінің RectTransform аумағында пайда болады.
[RequireComponent(typeof(RectTransform))]
public class UIParticles : MonoBehaviour
{
    public enum Preset { Custom, Embers, Sparkles, Leaves, Mist }

    [Header("Дайын баптау (ауыстырсаң — мәндер өзгереді)")]
    public Preset preset = Preset.Embers;
    [SerializeField, HideInInspector] Preset lastPreset = Preset.Custom;

    [Header("Пішін (бос болса — жұмсақ дөңгелек)")]
    public Sprite sprite;

    [Header("Саны")]
    public int maxParticles = 30;
    public float spawnPerSecond = 10f;
    public bool prewarm = true;

    [Header("Өмір ұзақтығы (сек, мин-макс)")]
    public Vector2 lifetime = new Vector2(2f, 4f);

    [Header("Жылдамдық (px/сек)")]
    public Vector2 velocityMin = new Vector2(-10f, 60f);
    public Vector2 velocityMax = new Vector2(10f, 140f);
    public float swayAmount = 20f;
    public float swaySpeed = 2f;

    [Header("Өлшем (px, мин-макс)")]
    public Vector2 size = new Vector2(6f, 14f);
    public float aspect = 1f;
    public float endSizeMultiplier = 0.5f;
    public Vector2 spinSpeed = Vector2.zero;

    [Header("Түс")]
    public Color startColor = new Color(1f, 0.85f, 0.4f, 1f);
    public Color endColor = new Color(1f, 0.3f, 0.05f, 1f);
    [Range(0f, 1f)] public float twinkle = 0f;

    class P
    {
        public RectTransform rt; public Image img;
        public Vector2 pos, vel;
        public float life, maxLife, size, rot, spin, phase;
        public bool alive;
    }

    readonly List<P> pool = new List<P>();
    RectTransform area;
    float acc;
    static Sprite softCircle;

    void Reset() { ApplyPreset(); }

    void OnValidate()
    {
        if (preset != lastPreset) ApplyPreset();
    }

    public void ApplyPreset()
    {
        lastPreset = preset;
        switch (preset)
        {
            case Preset.Embers:
                maxParticles = 40; spawnPerSecond = 12f; lifetime = new Vector2(2f, 4f);
                velocityMin = new Vector2(-15f, 50f); velocityMax = new Vector2(15f, 130f);
                swayAmount = 15f; swaySpeed = 2.5f;
                size = new Vector2(5f, 12f); aspect = 1f; endSizeMultiplier = 0.3f; spinSpeed = Vector2.zero;
                startColor = new Color(1f, 0.85f, 0.4f, 1f); endColor = new Color(1f, 0.3f, 0.05f, 1f);
                twinkle = 0.3f; break;
            case Preset.Sparkles:
                maxParticles = 25; spawnPerSecond = 8f; lifetime = new Vector2(1f, 2.5f);
                velocityMin = new Vector2(-15f, -15f); velocityMax = new Vector2(15f, 15f);
                swayAmount = 0f; swaySpeed = 1f;
                size = new Vector2(4f, 10f); aspect = 1f; endSizeMultiplier = 0.2f; spinSpeed = Vector2.zero;
                startColor = new Color(1f, 0.97f, 0.75f, 1f); endColor = new Color(1f, 0.85f, 0.4f, 1f);
                twinkle = 0.6f; break;
            case Preset.Leaves:
                maxParticles = 15; spawnPerSecond = 2f; lifetime = new Vector2(5f, 8f);
                velocityMin = new Vector2(15f, -50f); velocityMax = new Vector2(50f, -90f);
                swayAmount = 35f; swaySpeed = 1.5f;
                size = new Vector2(10f, 18f); aspect = 0.5f; endSizeMultiplier = 1f; spinSpeed = new Vector2(-90f, 90f);
                startColor = new Color(0.55f, 0.8f, 0.3f, 0.95f); endColor = new Color(0.85f, 0.75f, 0.3f, 0.9f);
                twinkle = 0f; break;
            case Preset.Mist:
                maxParticles = 12; spawnPerSecond = 0.8f; lifetime = new Vector2(8f, 14f);
                velocityMin = new Vector2(8f, -2f); velocityMax = new Vector2(25f, 2f);
                swayAmount = 5f; swaySpeed = 0.3f;
                size = new Vector2(150f, 300f); aspect = 0.5f; endSizeMultiplier = 1.3f; spinSpeed = Vector2.zero;
                startColor = new Color(1f, 1f, 1f, 0.18f); endColor = new Color(1f, 1f, 1f, 0.18f);
                twinkle = 0f; break;
        }
    }

    void Awake()
    {
        area = (RectTransform)transform;
        if (sprite == null) sprite = GetSoftCircle();
        for (int i = 0; i < maxParticles; i++)
        {
            var go = new GameObject("p", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(transform, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false; // батырмаларға кедергі жасамайды
            go.SetActive(false);
            pool.Add(new P { rt = rt, img = img });
        }
    }

    void OnEnable()
    {
        acc = 0f;
        if (!prewarm) return;
        float avgLife = (lifetime.x + lifetime.y) * 0.5f;
        int n = Mathf.Min(pool.Count, Mathf.RoundToInt(spawnPerSecond * avgLife));
        for (int i = 0; i < n; i++) Spawn(Random.value);
    }

    void OnDisable()
    {
        foreach (var p in pool) { p.alive = false; if (p.rt) p.rt.gameObject.SetActive(false); }
    }

    void Spawn(float ageFraction)
    {
        P p = null;
        foreach (var q in pool) if (!q.alive) { p = q; break; }
        if (p == null) return;

        Rect r = area.rect;
        p.pos = new Vector2(Random.Range(r.xMin, r.xMax), Random.Range(r.yMin, r.yMax));
        p.vel = new Vector2(Random.Range(velocityMin.x, velocityMax.x), Random.Range(velocityMin.y, velocityMax.y));
        p.maxLife = Random.Range(lifetime.x, lifetime.y);
        p.life = p.maxLife * ageFraction;
        p.pos += p.vel * p.life;
        p.size = Random.Range(size.x, size.y);
        p.spin = Random.Range(spinSpeed.x, spinSpeed.y);
        p.rot = Random.Range(0f, 360f);
        p.phase = Random.Range(0f, 6.2832f);
        p.alive = true;
        p.img.color = Color.clear;
        p.rt.gameObject.SetActive(true);
    }

    void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        float now = Time.unscaledTime;

        acc += spawnPerSecond * dt;
        while (acc >= 1f) { acc -= 1f; Spawn(0f); }

        foreach (var p in pool)
        {
            if (!p.alive) continue;
            p.life += dt;
            if (p.life >= p.maxLife) { p.alive = false; p.rt.gameObject.SetActive(false); continue; }

            float t = p.life / p.maxLife;
            p.pos += p.vel * dt;
            float sway = Mathf.Sin(now * swaySpeed + p.phase) * swayAmount;
            p.rt.localPosition = new Vector3(p.pos.x + sway, p.pos.y, 0f);

            float fade = Mathf.Sin(t * Mathf.PI); // біртіндеп пайда болып, біртіндеп жоғалады
            if (twinkle > 0f) fade *= 1f - twinkle * (0.5f + 0.5f * Mathf.Sin(now * 12f + p.phase * 3f));
            Color c = Color.Lerp(startColor, endColor, t);
            c.a *= fade;
            p.img.color = c;

            float s = p.size * Mathf.Lerp(1f, endSizeMultiplier, t);
            p.rt.sizeDelta = new Vector2(s, s * aspect);
            if (p.spin != 0f) { p.rot += p.spin * dt; p.rt.localRotation = Quaternion.Euler(0f, 0f, p.rot); }
        }
    }

    static Sprite GetSoftCircle()
    {
        if (softCircle) return softCircle;
        const int N = 64;
        var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[N * N];
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                a = Mathf.Pow(a, 1.6f);
                px[y * N + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        softCircle = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), 100f);
        return softCircle;
    }
}
