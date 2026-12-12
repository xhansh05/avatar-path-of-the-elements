using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Unity ашылғанда (немесе скрипттер қайта жүктелгенде) MainMenuScene-де
/// анимациялы мұқаба әлі жоқ болса, оны өзі орнатып, сахнаны сақтайды.
/// Қазір қай сахна ашық тұрса да жұмыс істейді. Тек бір рет орындалады.
/// </summary>
[InitializeOnLoad]
public static class MainMenuFxAutoSetup
{
    private const string TriedKey = "AvatarMenuFx_AutoSetupTried";

    static MainMenuFxAutoSetup()
    {
        EditorApplication.delayCall += TryRun;
    }

    private static void TryRun()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += TryRun;
            return;
        }
        if (SessionState.GetBool(TriedKey, false)) return;
        SessionState.SetBool(TriedKey, true);

        string path = MainMenuFxSetup.ScenePath;
        if (!File.Exists(path)) return;
        if (File.ReadAllText(path).Contains("m_Name: AnimatedBackground")) return; // бұрын орнатылған

        Scene scene = SceneManager.GetSceneByPath(path);
        bool openedHere = false;
        if (!scene.IsValid() || !scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            openedHere = true;
        }

        try
        {
            if (MainMenuFxSetup.Run(scene))
            {
                EditorSceneManager.SaveScene(scene);
                Debug.Log("[Avatar Menu] MainMenuScene автоматты түрде жаңартылып, сақталды.");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("[Avatar Menu] Автоматты орнату сәтсіз: " + e);
        }
        finally
        {
            if (openedHere && SceneManager.sceneCount > 1)
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
