using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Бір батырмамен анимациялы мұқабаны MainMenuScene ішіне орнатады.
/// Мәзір: Tools ▸ Avatar Menu ▸ Setup Animated Main Menu
/// Кнопкаларға, олардың OnClick-тарына, MusicSlider-ге және AudioManager-ге тиіспейді.
/// Ескі BackgroundImage өшпейді, тек жасырылады (қайтару үшін қайта қосуға болады).
/// </summary>
public static class MainMenuFxSetup
{
    private const string Root = "Assets/Art/MainMenu";
    private const string Tex = Root + "/Textures";
    private const string Mats = Root + "/Materials";

    // Бастапқы суреттің өлшемі (пиксель) — барлық қабаттар осыған қарай орналасады
    private const float W = 1671f;
    private const float H = 941f;

    public const string ScenePath = "Assets/Scenes/MainMenuScene.unity";

    [MenuItem("Tools/Avatar Menu/Setup Animated Main Menu")]
    public static void Setup()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.name.Contains("MainMenu") &&
            !EditorUtility.DisplayDialog("Avatar Menu", $"Ашық сахна: {scene.name}. MainMenuScene емес сияқты. Жалғастыру керек пе?", "Иә", "Жоқ"))
        {
            return;
        }
        if (Run(scene))
        {
            EditorUtility.DisplayDialog("Avatar Menu",
                "Дайын! Анимациялы мұқаба қосылды.\n\nЕнді сахнаны сақтаңыз: Ctrl+S.\nКнопкалар мен музыка өзгеріссіз қалды.", "OK");
        }
    }

    /// <summary>Берілген сахнаға анимациялы мұқабаны орнатады. Сәтті болса true.</summary>
    public static bool Run(Scene scene)
    {

        ConfigureTextures();

        GameObject canvasGO = null;
        foreach (GameObject go in scene.GetRootGameObjects())
        {
            if (go.GetComponent<Canvas>() != null && go.name == "Canvas") { canvasGO = go; break; }
        }
        if (canvasGO == null)
        {
            Debug.LogError("[Avatar Menu] Сахнадан \"Canvas\" табылмады: " + scene.path);
            return false;
        }

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        Undo.RecordObject(canvas, "Canvas shader channels");
        canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;

        Transform oldBg = canvasGO.transform.Find("BackgroundImage");
        Transform existing = canvasGO.transform.Find("AnimatedBackground");
        if (existing != null) Undo.DestroyObjectImmediate(existing.gameObject);

        // ---- Материалдар
        Texture2D noise = Load<Texture2D>(Tex + "/FX_Noise.png");
        Material bgMat = Mat("BackgroundFX", "AvatarMenu/UI Background FX");
        bgMat.SetTexture("_FxMask", Load<Texture2D>(Tex + "/BG_FxMask.png"));
        Material heroMat = Mat("HeroDeform", "AvatarMenu/UI Hero Deform");
        Material airBack = Mat("AirStreams_Back", "AvatarMenu/UI Air Streams");
        airBack.SetFloat("_Front", 0f);
        airBack.SetColor("_Color", new Color(0.85f, 0.95f, 1f, 0.55f));
        Material airFront = Mat("AirStreams_Front", "AvatarMenu/UI Air Streams");
        airFront.SetFloat("_Front", 1f);
        Material smokeMat = Mat("VolcanoSmoke", "AvatarMenu/UI Volcano Smoke");
        smokeMat.SetTexture("_NoiseTex", noise);
        Material cloudsMat = Mat("Clouds", "AvatarMenu/UI Drifting Clouds");
        cloudsMat.SetTexture("_NoiseTex", noise);
        Material sparksMat = Mat("Sparks", "AvatarMenu/UI Sparks");
        AssetDatabase.SaveAssets();

        // ---- Иерархия
        RectTransform root = NewUI("AnimatedBackground", canvasGO.transform);
        Stretch(root);
        root.SetSiblingIndex(oldBg != null ? oldBg.GetSiblingIndex() + 1 : 0);
        Undo.RegisterCreatedObjectUndo(root.gameObject, "Animated Main Menu");

        RectTransform art = NewUI("Art", root);
        Stretch(art);
        AspectRatioFitter fitter = art.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = W / H;

        Image bg = NewUI("Background", art).gameObject.AddComponent<Image>();
        Stretch(bg.rectTransform);
        bg.sprite = Load<Sprite>(Tex + "/BG_NoHero.png");
        bg.material = bgMat;
        bg.raycastTarget = false;

        RawImage cloudsSky = Raw("CloudsSky", art, noise, cloudsMat, 0, 0, 470, 240);
        cloudsSky.color = new Color(1f, 1f, 1f, 0.6f);
        RawImage smoke = Raw("VolcanoSmoke", art, noise, smokeMat, 1330, 0, 1600, 228);
        RawImage sparks = Raw("Sparks", art, null, sparksMat, 1180, 180, 1671, 941);
        Raw("AirStreams_Back", art, null, airBack, 480, 300, 1130, 800);

        HeroDeformGraphic hero = NewUI("Hero", art).gameObject.AddComponent<HeroDeformGraphic>();
        Place(hero.rectTransform, 530, 344, 972, 775);
        hero.material = heroMat;
        hero.raycastTarget = false;
        SerializedObject so = new SerializedObject(hero);
        so.FindProperty("heroTexture").objectReferenceValue = Load<Texture2D>(Tex + "/Hero.png");
        so.FindProperty("weightsTexture").objectReferenceValue = Load<Texture2D>(Tex + "/HeroWeights.png");
        so.ApplyModifiedPropertiesWithoutUndo();

        Raw("AirStreams_Front", art, null, airFront, 480, 300, 1130, 800);
        RawImage cloudsLow = Raw("CloudsLow", art, noise, cloudsMat, 0, 520, 580, 941);
        cloudsLow.color = new Color(1f, 1f, 1f, 0.85f);

        MainMenuFxQuality quality = root.gameObject.AddComponent<MainMenuFxQuality>();
        SerializedObject qso = new SerializedObject(quality);
        SerializedProperty list = qso.FindProperty("optionalEffects");
        list.arraySize = 2;
        list.GetArrayElementAtIndex(0).objectReferenceValue = sparks.gameObject;
        list.GetArrayElementAtIndex(1).objectReferenceValue = cloudsSky.gameObject;
        qso.ApplyModifiedPropertiesWithoutUndo();

        if (oldBg != null)
        {
            Undo.RecordObject(oldBg.gameObject, "Hide old background");
            oldBg.gameObject.SetActive(false);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("[Avatar Menu] Анимациялы мұқаба орнатылды: " + scene.path);
        return true;
    }

    // ---------- Көмекші әдістер ----------

    private static void ConfigureTextures()
    {
        Importer(Tex + "/BG_NoHero.png", ti =>
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 2048;
        });
        Importer(Tex + "/Hero.png", ti =>
        {
            ti.textureType = TextureImporterType.Default;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 1024;
        });
        Importer(Tex + "/HeroWeights.png", ti =>
        {
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = false;
            ti.isReadable = true;
            ti.alphaSource = TextureImporterAlphaSource.FromInput;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 512;
        });
        Importer(Tex + "/BG_FxMask.png", ti =>
        {
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = false;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 1024;
        });
        Importer(Tex + "/FX_Noise.png", ti =>
        {
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = false;
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.maxTextureSize = 256;
        });
    }

    private static void Importer(string path, System.Action<TextureImporter> apply)
    {
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null)
        {
            Debug.LogError("[Avatar Menu] Текстура табылмады: " + path);
            return;
        }
        apply(ti);
        ti.SaveAndReimport();
    }

    private static T Load<T>(string path) where T : Object
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null) Debug.LogError("[Avatar Menu] Табылмады: " + path);
        return asset;
    }

    private static Material Mat(string name, string shaderName)
    {
        if (!AssetDatabase.IsValidFolder(Mats)) AssetDatabase.CreateFolder(Root, "Materials");
        string path = Mats + "/" + name + ".mat";
        Shader shader = Shader.Find(shaderName);
        if (shader == null) shader = FindShaderAsset(shaderName);
        if (shader == null) Debug.LogError("[Avatar Menu] Шейдер табылмады: " + shaderName);

        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, path);
        }
        else if (shader != null)
        {
            m.shader = shader;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Shader FindShaderAsset(string shaderName)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Shader", new[] { Root + "/Shaders" }))
        {
            Shader sh = AssetDatabase.LoadAssetAtPath<Shader>(AssetDatabase.GUIDToAssetPath(guid));
            if (sh != null && sh.name == shaderName) return sh;
        }
        return null;
    }

    private static RectTransform NewUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    /// <summary>Суреттегі пиксель координаталары бойынша (сол-жоғарыдан) орналастырады.</summary>
    private static void Place(RectTransform rt, float x0, float y0, float x1, float y1)
    {
        rt.anchorMin = new Vector2(x0 / W, 1f - y1 / H);
        rt.anchorMax = new Vector2(x1 / W, 1f - y0 / H);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static RawImage Raw(string name, Transform parent, Texture tex, Material mat, float x0, float y0, float x1, float y1)
    {
        RawImage img = NewUI(name, parent).gameObject.AddComponent<RawImage>();
        Place(img.rectTransform, x0, y0, x1, y1);
        img.texture = tex;
        img.material = mat;
        img.raycastTarget = false;
        return img;
    }
}
