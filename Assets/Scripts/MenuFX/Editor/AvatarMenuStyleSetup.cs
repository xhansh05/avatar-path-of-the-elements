using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

// Мәзір: Tools > Avatar > Мәзірді видеодағыдай безендіру
// Басты мәзір батырмаларын "Avatar menu animated.mp4" видеосындағыдай етеді:
// алтын PLAY + көкшіл LEVELS / SETTINGS / MUSIC, иконкалар, Lora шрифті,
// стихия белгілері, ұшып кіру/тыныс алу анимациясы, жапырақтар.
// Қайта іске қосуға болады: бар объектілерді жаңадан жасамай, жаңартады.
public static class AvatarMenuStyleSetup
{
    const string ArtDir = "Assets/Art/MenuUI";
    const string FontPath = ArtDir + "/Lora-Bold.ttf";
    const string FontAssetPath = ArtDir + "/Lora-Bold SDF.asset";

    struct Btn
    {
        public string name, sprite, icon; public bool gold; public float y;
        public Btn(string n, string s, string i, bool g, float yy) { name = n; sprite = s; icon = i; gold = g; y = yy; }
    }

    // Видеодағы реттілік және орындар (1920x1080 канвас бірлігінде, экран ортасынан)
    static readonly Btn[] Buttons =
    {
        new Btn("Play_Button",        "btn_gold",  "icon_play",     true,   16f),
        new Btn("Levels_Button",      "btn_slate", "icon_levels",   false, -93f),
        new Btn("OpenSettingsButton", "btn_slate", "icon_settings", false, -198f),
        new Btn("MusicToggleButton",  "btn_slate", "icon_music",    false, -303f),
    };

    const float GoldW = 430f, GoldH = 96f, SlateW = 400f, SlateH = 84f;
    const float LeftX = 30f;

    [MenuItem("Tools/Avatar/Мәзірді видеодағыдай безендіру")]
    static void Apply()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (!canvas) { EditorUtility.DisplayDialog("Avatar", "Сахнада Canvas табылмады.", "OK"); return; }
        canvas = canvas.rootCanvas;
        Transform safe = canvas.transform.Find("SafeArea");
        if (!safe) { EditorUtility.DisplayDialog("Avatar", "Canvas ішінде SafeArea табылмады.", "OK"); return; }

        PrepareSprites();
        TMP_FontAsset font = GetOrCreateFont();

        // --- Батырмалар ---
        for (int i = 0; i < Buttons.Length; i++)
        {
            Btn b = Buttons[i];
            Transform t = safe.Find(b.name);
            if (!t) { Debug.LogWarning("[AvatarMenuStyle] Табылмады: " + b.name); continue; }
            StyleButton(t.gameObject, b, i, font, safe);
        }

        // Видеода дыбыс жолағы жоқ — басты экраннан жасырамыз (Settings ішінде дыбыс бар).
        Transform slider = safe.Find("MusicSlider");
        if (slider) { Undo.RecordObject(slider.gameObject, "Hide slider"); slider.gameObject.SetActive(false); }

        // --- Стихия белгілері (тақырыптың астында) ---
        Transform art = canvas.transform.Find("AnimatedBackground/Art");
        if (art) BuildElementsRow(art);
        else Debug.LogWarning("[AvatarMenuStyle] AnimatedBackground/Art табылмады — стихия белгілері қосылмады.");

        // --- Жапырақтар видеодағыдай ---
        TuneLeaves(canvas.transform);

        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        EditorSceneManager.SaveScene(canvas.gameObject.scene);
        Debug.Log("[AvatarMenuStyle] Дайын: мәзір видеодағыдай безендірілді және сахна сақталды.");
    }

    // ---------------------------------------------------------------- buttons
    static void StyleButton(GameObject go, Btn b, int index, TMP_FontAsset font, Transform safe)
    {
        float w = b.gold ? GoldW : SlateW, h = b.gold ? GoldH : SlateH;
        float x = b.gold ? LeftX : LeftX + 15f;

        var rt = (RectTransform)go.transform;
        Undo.RecordObject(rt, "Style button");
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);           // ортасынан үлкейіп-кішірейеді
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x + w * 0.5f, b.y);
        rt.localScale = Vector3.one;

        var img = go.GetComponent<Image>();
        Undo.RecordObject(img, "Style button");
        img.sprite = LoadSprite(b.sprite);
        img.type = Image.Type.Simple;
        img.color = Color.white;
        img.preserveAspect = false;

        var btn = go.GetComponent<Button>();
        if (btn)
        {
            Undo.RecordObject(btn, "Style button");
            btn.transition = Selectable.Transition.ColorTint;
            var c = btn.colors;
            c.normalColor = Color.white;
            c.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            c.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            c.selectedColor = Color.white;
            c.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);
            c.colorMultiplier = 1f; c.fadeDuration = 0.1f;
            btn.colors = c;
        }

        // Ескі спрайттың бос жиегіне арналған шектеуді алып тастаймыз — жаңа спрайт толық.
        var hit = go.GetComponent<VisibleButtonHitArea>();
        if (hit) Undo.DestroyObjectImmediate(hit);

        // Иконка
        Image icon = GetOrCreateChildImage(go.transform, "Icon");
        icon.sprite = LoadSprite(b.icon);
        icon.raycastTarget = false;
        icon.preserveAspect = true;
        var irt = icon.rectTransform;
        irt.anchorMin = irt.anchorMax = new Vector2(0f, 0.5f);
        irt.pivot = new Vector2(0.5f, 0.5f);
        float isz = h * 0.56f;
        irt.sizeDelta = new Vector2(isz, isz);
        irt.anchoredPosition = new Vector2(w * 0.215f, 0f);

        // Мәтін
        var text = go.GetComponentInChildren<TMP_Text>(true);
        if (text)
        {
            Undo.RecordObject(text, "Style text");
            Undo.RecordObject(text.rectTransform, "Style text");
            if (font) text.font = font;
            text.fontStyle = FontStyles.UpperCase;
            text.enableAutoSizing = true;
            text.fontSizeMax = Mathf.Round(h * 0.40f);
            text.fontSizeMin = 16f;
            text.fontSize = text.fontSizeMax;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.characterSpacing = 1.5f;
            text.color = b.gold ? new Color32(255, 236, 182, 255) : new Color32(214, 241, 247, 255);
            text.raycastTarget = false;
            var trt = text.rectTransform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.pivot = new Vector2(0.5f, 0.5f);
            trt.offsetMin = new Vector2(w * 0.33f, h * 0.12f);
            trt.offsetMax = new Vector2(-w * 0.11f, -h * 0.12f);
            text.transform.SetAsLastSibling();
        }

        // Анимация: кезекпен ұшып кіру + тыныс алу + басқанда кішірею
        var fx = go.GetComponent<UIButtonFX>();
        if (!fx) fx = Undo.AddComponent<UIButtonFX>(go);
        Undo.RecordObject(fx, "Button FX");
        fx.playIntro = true;
        fx.autoStagger = false;
        fx.introDelay = 0.25f + index * 0.12f;
        fx.introDuration = 0.6f;
        fx.introOffset = new Vector2(-520f, 0f);
        fx.breatheAmount = b.gold ? 0.012f : 0.006f;
        fx.breatheSpeed = 0.45f;
        fx.hoverScale = 1.05f;
        fx.pressScale = 0.94f;

        // PLAY артындағы алтын жарқыл (батырмамен бірге ұшып кіреді, жайлап жыпылықтайды)
        if (b.gold)
        {
            Transform gt = safe.Find("Play_Glow");
            GameObject glowGo;
            if (gt) glowGo = gt.gameObject;
            else
            {
                glowGo = new GameObject("Play_Glow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                Undo.RegisterCreatedObjectUndo(glowGo, "Play glow");
                glowGo.transform.SetParent(safe, false);
            }
            glowGo.transform.SetSiblingIndex(go.transform.GetSiblingIndex()); // батырманың артында
            var grt = (RectTransform)glowGo.transform;
            grt.anchorMin = grt.anchorMax = new Vector2(0f, 0.5f);
            grt.pivot = new Vector2(0.5f, 0.5f);
            grt.sizeDelta = new Vector2(w * (1000f / 860f), h * (332f / 192f));
            grt.anchoredPosition = rt.anchoredPosition;
            var gimg = glowGo.GetComponent<Image>();
            gimg.sprite = LoadSprite("btn_gold_glow");
            gimg.raycastTarget = false;
            gimg.color = new Color(1f, 1f, 1f, 0.7f);

            var gfx = glowGo.GetComponent<UIButtonFX>();
            if (!gfx) gfx = Undo.AddComponent<UIButtonFX>(glowGo);
            gfx.playIntro = true; gfx.autoStagger = false;
            gfx.introDelay = fx.introDelay; gfx.introDuration = fx.introDuration; gfx.introOffset = fx.introOffset;
            gfx.breatheAmount = fx.breatheAmount; gfx.breatheSpeed = fx.breatheSpeed;
            gfx.hoverScale = 1f; gfx.pressScale = 1f;

            fx.glow = gimg; fx.glowMin = 0.45f; fx.glowMax = 1f; fx.glowSpeed = 0.5f;
        }
    }

    // ---------------------------------------------------------------- elements row
    static void BuildElementsRow(Transform art)
    {
        Transform rowT = art.Find("ElementsRow");
        GameObject row;
        if (rowT) row = rowT.gameObject;
        else
        {
            row = new GameObject("ElementsRow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            Undo.RegisterCreatedObjectUndo(row, "Elements row");
            row.transform.SetParent(art, false);
        }
        row.transform.SetAsLastSibling();
        var rrt = (RectTransform)row.transform;
        // BG_NoHero суретінде тақырып пен шиыршық арасындағы бос жол
        rrt.anchorMin = new Vector2(0.385f, 0.727f);
        rrt.anchorMax = new Vector2(0.615f, 0.761f);
        rrt.offsetMin = rrt.offsetMax = Vector2.zero;
        var rimg = row.GetComponent<Image>();
        rimg.sprite = LoadSprite("elements_row");
        rimg.raycastTarget = false;
        rimg.color = new Color(1f, 1f, 1f, 0.9f);

        string[] names = { "el_water", "el_earth", "el_fire", "el_air" };
        float[] speeds = { 0.45f, 0.38f, 0.6f, 0.42f };
        for (int i = 0; i < names.Length; i++)
        {
            Image e = GetOrCreateChildImage(row.transform, names[i]);
            e.sprite = LoadSprite(names[i]);
            e.raycastTarget = false;
            e.preserveAspect = true;
            var ert = e.rectTransform;
            float cx = 0.2f + 0.2f * i;
            ert.anchorMin = new Vector2(cx - 0.06f, -0.25f);
            ert.anchorMax = new Vector2(cx + 0.06f, 1.25f);
            ert.offsetMin = ert.offsetMax = Vector2.zero;

            var pulse = e.GetComponent<UIGlowPulse>();
            if (!pulse) pulse = Undo.AddComponent<UIGlowPulse>(e.gameObject);
            pulse.minAlpha = 0.55f; pulse.maxAlpha = 1f; pulse.speed = speeds[i]; pulse.randomPhase = true;
        }
    }

    // ---------------------------------------------------------------- leaves
    static void TuneLeaves(Transform canvas)
    {
        Transform fxRoot = canvas.Find("MenuFX");
        if (!fxRoot) return;
        foreach (var p in fxRoot.GetComponentsInChildren<UIParticles>(true))
        {
            if (p.preset != UIParticles.Preset.Leaves) continue;
            Undo.RecordObject(p, "Leaves");
            p.sprite = LoadSprite("leaf");
            p.maxParticles = 22; p.spawnPerSecond = 2.6f;
            p.size = new Vector2(16f, 26f); p.aspect = 0.55f;
            p.startColor = Color.white; p.endColor = new Color(1f, 1f, 1f, 0.9f);
            var rt = (RectTransform)p.transform;
            Undo.RecordObject(rt, "Leaves");
            rt.anchorMin = new Vector2(0f, 0.25f); rt.anchorMax = new Vector2(0.55f, 1f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }

    // ---------------------------------------------------------------- helpers
    static Image GetOrCreateChildImage(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        GameObject go;
        if (t) go = t.gameObject;
        else
        {
            go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            go.transform.SetParent(parent, false);
        }
        var img = go.GetComponent<Image>();
        Undo.RecordObject(img, "Image");
        Undo.RecordObject(go.transform, "Image");
        return img;
    }

    static void PrepareSprites()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtDir }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;
            bool changed = false;
            if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; changed = true; }
            if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; changed = true; }
            if (ti.mipmapEnabled) { ti.mipmapEnabled = false; changed = true; }
            if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; changed = true; }
            if (ti.wrapMode != TextureWrapMode.Clamp) { ti.wrapMode = TextureWrapMode.Clamp; changed = true; }
            if (changed) ti.SaveAndReimport();
        }
    }

    static Sprite LoadSprite(string name)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/" + name + ".png");
        if (!s) Debug.LogWarning("[AvatarMenuStyle] Спрайт табылмады: " + name);
        return s;
    }

    static TMP_FontAsset GetOrCreateFont()
    {
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (existing) return existing;
        var ttf = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (!ttf) { Debug.LogWarning("[AvatarMenuStyle] Lora-Bold.ttf табылмады, ескі шрифт қалады."); return null; }

        var fa = TMP_FontAsset.CreateFontAsset(ttf, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, false);
        if (!fa) return null;
        fa.name = "Lora-Bold SDF";
        AssetDatabase.CreateAsset(fa, FontAssetPath);
        if (fa.atlasTextures != null && fa.atlasTextures.Length > 0 && fa.atlasTextures[0])
        {
            fa.atlasTextures[0].name = "Lora-Bold SDF Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
        }
        if (fa.material)
        {
            fa.material.name = "Lora-Bold SDF Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
        }
        // Lora-да жоқ таңба болса — әдепкі шрифтке ауысады
        if (TMP_Settings.defaultFontAsset)
            fa.fallbackFontAssetTable = new List<TMP_FontAsset> { TMP_Settings.defaultFontAsset };
        // Мәзірдегі мәтіндерді алдын ала атласқа салып қоямыз (en/ru/kk)
        fa.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789:.,!?-' " +
                            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯӘҒҚҢӨҰҮҺІ", out _);
        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
        return fa;
    }
}
