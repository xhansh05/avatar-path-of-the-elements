using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Runtime-only wiring keeps the existing scene and button callbacks intact.
public sealed class ElementalMenuSound : MonoBehaviour, IPointerEnterHandler,
    IPointerClickHandler, ISubmitHandler
{
    private static AudioSource source;
    private static AudioClip hover;
    private static AudioClip click;
    private static AudioClip back;
    private Button button;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        source = null;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // sceneLoaded alone is insufficient when Enter Play Mode skips scene reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InitializeOpenScenes()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
            OnSceneLoaded(SceneManager.GetSceneAt(i), LoadSceneMode.Additive);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ElementalMusicPlayer.PlayScene(scene.name);
        if (scene.name != "MainMenuScene") return;
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "Elemental Menu Melody") return;
        if (source == null)
        {
            var audioObject = new GameObject("Elemental Menu Sounds");
            DontDestroyOnLoad(audioObject);
            source = audioObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            hover = Resources.Load<AudioClip>("ElementalSounds/UI_Hover");
            click = Resources.Load<AudioClip>("ElementalSounds/UI_Click");
            back = Resources.Load<AudioClip>("ElementalSounds/UI_Back");
        }
        foreach (var root in scene.GetRootGameObjects())
            foreach (var target in root.GetComponentsInChildren<Button>(true))
                if (target.GetComponent<ElementalMenuSound>() == null)
                    target.gameObject.AddComponent<ElementalMenuSound>();

        foreach (var root in scene.GetRootGameObjects())
            foreach (var settings in root.GetComponentsInChildren<MusicSettingsUI>(true))
                settings.BindMenuMusicSource(ElementalMusicPlayer.MenuSource);

    }

    private void Awake() { button = GetComponent<Button>(); }

    private void Play(AudioClip clip, float gain)
    {
        if (button == null || !button.IsInteractable() || source == null || clip == null) return;
        if (PlayerPrefs.GetInt("sfx_muted", 0) == 1) return;
        source.PlayOneShot(clip, gain * PlayerPrefs.GetFloat("Audio_SfxVol", 0.8f));
    }

    public void OnPointerEnter(PointerEventData data) { Play(hover, 0.22f); }
    public void OnPointerClick(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Left) PlayClick();
    }
    public void OnSubmit(BaseEventData data) { PlayClick(); }
    private void PlayClick()
    {
        string label = gameObject.name.ToLowerInvariant();
        Play(label.Contains("back") || label.Contains("close") ? back : click, 0.5f);
    }
}
