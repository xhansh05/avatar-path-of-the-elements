using UnityEditor;
using UnityEngine;

// Мәзір: Tools > Avatar > Мәзірге эффекттер қосу
public static class MenuFXSetup
{
    [MenuItem("Tools/Avatar/Мәзірге эффекттер қосу")]
    static void AddEffects()
    {
        Canvas canvas = Selection.activeGameObject ? Selection.activeGameObject.GetComponentInParent<Canvas>() : null;
        if (!canvas) canvas = Object.FindFirstObjectByType<Canvas>();
        if (!canvas)
        {
            EditorUtility.DisplayDialog("Avatar FX", "Сахнада Canvas табылмады.", "OK");
            return;
        }
        canvas = canvas.rootCanvas;

        var root = new GameObject("MenuFX", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(root, "Add Menu FX");
        var rrt = (RectTransform)root.transform;
        rrt.SetParent(canvas.transform, false);
        Stretch(rrt, Vector2.zero, Vector2.one);
        // Фоннан кейін, батырмалардан бұрын: SafeArea болса, дәл соның алдына қоямыз.
        Transform safeArea = canvas.transform.Find("SafeArea");
        if (safeArea) rrt.SetSiblingIndex(safeArea.GetSiblingIndex());
        else rrt.SetSiblingIndex(Mathf.Min(1, canvas.transform.childCount - 1));

        Make(rrt, "Mist (тұман)",        UIParticles.Preset.Mist,     new Vector2(0f, 0f),       new Vector2(1f, 0.35f));
        Make(rrt, "Leaves (жапырақ)",    UIParticles.Preset.Leaves,   new Vector2(0f, 0.35f),    new Vector2(0.35f, 1f));
        Make(rrt, "Sparkles (жарқыл)",   UIParticles.Preset.Sparkles, new Vector2(0.38f, 0.4f),  new Vector2(0.62f, 0.8f));
        Make(rrt, "Embers (ұшқын)",      UIParticles.Preset.Embers,   new Vector2(0.68f, 0f),    new Vector2(1f, 0.7f));

        Selection.activeGameObject = root;
    }

    static void Make(RectTransform parent, string name, UIParticles.Preset preset, Vector2 min, Vector2 max)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        Stretch(rt, min, max);
        var p = go.AddComponent<UIParticles>();
        p.preset = preset;
        p.ApplyPreset();
    }

    static void Stretch(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min; rt.anchorMax = max;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }
}
