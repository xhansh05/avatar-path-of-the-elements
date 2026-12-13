using UnityEngine;

// Keeps both tracks alive across scene loading so they can overlap during the fade.
public sealed class ElementalMusicPlayer : MonoBehaviour
{
    private static ElementalMusicPlayer instance;
    public static bool IsActive => instance != null;
    public static AudioSource MenuSource => instance != null ? instance.menu : null;
    private AudioSource menu;
    private AudioSource game;
    private bool gameplay;
    private float blend;
    private float transitionStart = -1f;
    private float transitionFrom;
    private const float FadeSeconds = 2.5f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { instance = null; }

    public static void PlayScene(string sceneName)
    {
        if (instance == null)
        {
            var owner = new GameObject("Elemental Music Player");
            DontDestroyOnLoad(owner);
            instance = owner.AddComponent<ElementalMusicPlayer>();
            instance.menu = instance.CreateSource("Avatar_Main_Title");
            instance.game = instance.CreateSource("Avatar_State");
        }
        bool inMenu = sceneName == "MainMenuScene";
        if (instance.gameplay != !inMenu)
        {
            instance.transitionFrom = instance.blend;
            instance.transitionStart = -1f;
        }
        instance.gameplay = !inMenu;
        var target = inMenu ? instance.menu : instance.game;
        if (target.clip == null || target.isPlaying) return;
        target.time = inMenu ? 0f : Mathf.Min(9f, Mathf.Max(0f, target.clip.length - 0.1f));
        target.Play();
        Debug.Log("[Music] " + target.clip.name + " started at " + target.time + " seconds; crossfade 2.5s");
    }

    private AudioSource CreateSource(string resource)
    {
        var audio = gameObject.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.loop = true;
        audio.spatialBlend = 0f;
        audio.volume = 0f;
        audio.clip = Resources.Load<AudioClip>("ElementalSounds/" + resource);
        if (audio.clip == null) Debug.LogError("Missing music: " + resource);
        return audio;
    }

    private void LateUpdate()
    {
        // Start on the first rendered frame: scene-load stalls must not consume the fade.
        if (transitionStart < 0f) transitionStart = Time.realtimeSinceStartup;
        blend = Mathf.Lerp(transitionFrom, gameplay ? 1f : 0f,
            Mathf.Clamp01((Time.realtimeSinceStartup - transitionStart) / FadeSeconds));
        float volume = PlayerPrefs.GetInt("music_muted", 0) == 1
            ? 0f : Mathf.Clamp01(PlayerPrefs.GetFloat("music_volume", 0.8f));
        // Smoothstep avoids abrupt changes in volume at either end of the transition.
        float t = blend * blend * (3f - 2f * blend);
        menu.volume = volume * (1f - t);
        game.volume = volume * t;
        if (gameplay && blend >= 1f && menu.isPlaying) menu.Stop();
        if (!gameplay && blend <= 0f && game.isPlaying) game.Stop();
    }
}
