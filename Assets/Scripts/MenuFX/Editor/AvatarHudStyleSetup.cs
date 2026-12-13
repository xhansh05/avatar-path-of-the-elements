using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

// Мәзір: Tools > Avatar > Ойын HUD-ын макеттегідей ауыстыру
// GameScene-дегі жүрек, Scrolls мәтіні, Pause, D-pad және Jump батырмаларын
// "mockup_white.jpg" макетіндегідей етеді. Батырмалардың жұмыс логикасы өзгермейді.
// Қайта іске қосуға болады.
public static class AvatarHudStyleSetup
{
    const string Dir = "Assets/Art/HUD";
    const string ScenePath = "Assets/Scenes/GameScene.unity";
    const string FontPath = Dir + "/FiraSans-ExtraBold.ttf";
    const string FontAssetPath = Dir + "/FiraSans-ExtraBold SDF.asset";
    const string OutlineMatPath = Dir + "/FiraSans-ExtraBold SDF Outline.mat";

    [MenuItem("Tools/Avatar/Ойын HUD-ын макеттегідей ауыстыру")]
    static void Apply()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        PrepareSprites();
        TMP_FontAsset font = GetOrCreateFont();
        Material outline = GetOrCreateOutlineMaterial(font);

        // --- Жүректер ---
        string[] hearts = { "Heart", "Heart (1)", "Heart (2)" };
        for (int i = 0; i < hearts.Length; i++)
        {
            var go = Find(scene, hearts[i]);
            if (!go) continue;
            var img = go.GetComponent<Image>();
            Undo.RecordObject(img, "HUD"); Undo.RecordObject(go.transform, "HUD");
            img.sprite = Load("hud_heart"); img.color = Color.white; img.preserveAspect = true;
            SetRect(go, new Vector2(0, 1), new Vector2(0, 1), new Vector2(21f + 87f * i, -12f), new Vector2(96f, 93f));
        }

        // --- Scrolls мәтіні + иконка ---
        var score = Find(scene, "Score_Text");
        if (score)
        {
            Transform parent = score.transform.parent;
            Image icon = GetOrCreateImage(parent, "Scroll_Icon");
            icon.sprite = Load("hud_scroll"); icon.color = Color.white; icon.preserveAspect = true; icon.raycastTarget = false;
            icon.transform.SetSiblingIndex(score.transform.GetSiblingIndex());
            SetRect(icon.gameObject, new Vector2(0, 1), new Vector2(0, 1), new Vector2(30f, -120f), new Vector2(63f, 51f));

            var t = score.GetComponent<TMP_Text>();
            Undo.RecordObject(t, "HUD"); Undo.RecordObject(score.transform, "HUD");
            if (font) t.font = font;
            if (outline) t.fontSharedMaterial = outline;
            t.fontStyle = FontStyles.Normal;
            t.enableAutoSizing = false;
            t.fontSize = 42f;
            t.color = new Color32(255, 248, 232, 255);
            t.alignment = TextAlignmentOptions.MidlineLeft;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.raycastTarget = false;
            SetRect(score, new Vector2(0, 1), new Vector2(0, 1), new Vector2(100f, -110f), new Vector2(520f, 72f));
        }

        // --- Pause ---
        StyleRoundButton(Find(scene, "Pause_Button"), "hud_pause", new Vector2(1, 1), new Vector2(-37f, -37f), 126f);

        // --- Jump ---
        StyleRoundButton(Find(scene, "Jump_Button"), "hud_jump", new Vector2(1, 0), new Vector2(-32f, 29f), 216f);

        // --- D-pad (джойстик аймағы өзгермейді, тек суреті) ---
        var zone = Find(scene, "Joystick_Zone");
        if (zone)
        {
            Undo.RecordObject(zone.transform, "HUD");
            ((RectTransform)zone.transform).anchoredPosition = new Vector2(4f, 3f);
            var padImg = zone.transform.Find("Image");
            if (padImg)
            {
                var img = padImg.GetComponent<Image>();
                Undo.RecordObject(img, "HUD"); Undo.RecordObject(padImg, "HUD");
                img.sprite = Load("hud_dpad"); img.color = Color.white; img.preserveAspect = true;
                ((RectTransform)padImg).sizeDelta = new Vector2(288f, 288f);
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[AvatarHUD] Дайын: ойын HUD-ы макеттегідей ауыстырылды және GameScene сақталды.");
    }

    static void StyleRoundButton(GameObject go, string sprite, Vector2 anchor, Vector2 pos, float size)
    {
        if (!go) return;
        var img = go.GetComponent<Image>();
        Undo.RecordObject(img, "HUD");
        img.sprite = Load(sprite); img.color = Color.white; img.preserveAspect = true; img.type = Image.Type.Simple;
        SetRect(go, anchor, anchor, pos, new Vector2(size, size));

        var btn = go.GetComponent<Button>();
        if (btn)
        {
            Undo.RecordObject(btn, "HUD");
            btn.transition = Selectable.Transition.ColorTint;
            var c = btn.colors;
            c.normalColor = Color.white; c.highlightedColor = Color.white; c.selectedColor = Color.white;
            c.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            c.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);
            c.colorMultiplier = 1f; c.fadeDuration = 0.08f;
            btn.colors = c;
        }
        // Суретте белгі бар, сондықтан "Pause"/"Jump" жазуын жасырамыз
        var label = go.GetComponentInChildren<TMP_Text>(true);
        if (label) { Undo.RecordObject(label.gameObject, "HUD"); label.gameObject.SetActive(false); }
    }

    // ------------------------------------------------------------ helpers
    static void SetRect(GameObject go, Vector2 amin, Vector2 amax, Vector2 pos, Vector2 size)
    {
        var rt = (RectTransform)go.transform;
        Undo.RecordObject(rt, "HUD");
        rt.anchorMin = amin; rt.anchorMax = amax; rt.pivot = amin;
        rt.anchoredPosition = pos; rt.sizeDelta = size; rt.localScale = Vector3.one;
    }

    static GameObject Find(Scene scene, string name)
    {
        foreach (var root in scene.GetRootGameObjects())
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t.gameObject;
        Debug.LogWarning("[AvatarHUD] Табылмады: " + name);
        return null;
    }

    static Image GetOrCreateImage(Transform parent, string name)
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
        Undo.RecordObject(img, "HUD");
        return img;
    }

    static Sprite Load(string name)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(Dir + "/" + name + ".png");
        if (!s) Debug.LogWarning("[AvatarHUD] Спрайт табылмады: " + name);
        return s;
    }

    static void PrepareSprites()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Dir }))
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

    static TMP_FontAsset GetOrCreateFont()
    {
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (existing) return existing;
        var ttf = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (!ttf) { Debug.LogWarning("[AvatarHUD] FiraSans-ExtraBold.ttf табылмады."); return null; }
        var fa = TMP_FontAsset.CreateFontAsset(ttf, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, false);
        if (!fa) return null;
        fa.name = "FiraSans-ExtraBold SDF";
        AssetDatabase.CreateAsset(fa, FontAssetPath);
        if (fa.atlasTextures != null && fa.atlasTextures.Length > 0 && fa.atlasTextures[0])
        {
            fa.atlasTextures[0].name = "FiraSans-ExtraBold SDF Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
        }
        if (fa.material)
        {
            fa.material.name = "FiraSans-ExtraBold SDF Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
        }
        if (TMP_Settings.defaultFontAsset)
            fa.fallbackFontAssetTable = new List<TMP_FontAsset> { TMP_Settings.defaultFontAsset };
        fa.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789:.,!?-' " +
                            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
                            "ӘәҒғҚқҢңӨөҰұҮүҺһІі", out _);
        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
        return fa;
    }

    static Material GetOrCreateOutlineMaterial(TMP_FontAsset font)
    {
        if (!font || !font.material) return null;
        var mat = AssetDatabase.LoadAssetAtPath<Material>(OutlineMatPath);
        if (!mat)
        {
            mat = new Material(font.material) { name = "FiraSans-ExtraBold SDF Outline" };
            AssetDatabase.CreateAsset(mat, OutlineMatPath);
        }
        mat.shader = font.material.shader;
        mat.SetTexture("_MainTex", font.material.GetTexture("_MainTex"));
        mat.EnableKeyword("OUTLINE_ON");
        mat.SetFloat("_OutlineWidth", 0.38f);
        mat.SetColor("_OutlineColor", new Color32(42, 22, 8, 255));
        mat.SetFloat("_FaceDilate", 0.2f);
        mat.EnableKeyword("UNDERLAY_ON");
        mat.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, 0.35f));
        mat.SetFloat("_UnderlayOffsetX", 0.4f);
        mat.SetFloat("_UnderlayOffsetY", -0.6f);
        mat.SetFloat("_UnderlaySoftness", 0.3f);
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
        return mat;
    }
}
