using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer & Snapshots")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioMixerSnapshot normalSnapshot;
    [SerializeField] private AudioMixerSnapshot pausedSnapshot;
    [SerializeField] private float snapshotTransitionTime = 0.25f;
    [SerializeField] private string musicVolumeParam = "MusicVolume";
    [SerializeField] private string sfxVolumeParam = "SFXVolume";

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSourceA;
    [SerializeField] private AudioSource musicSourceB;

    [Header("Music Tracks")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip levelMusic;
    [SerializeField] private float crossfadeDuration = 1.0f;

    [Header("SFX Clips (with variation)")]
    [SerializeField] private AudioClip[] jumpMoveClips;
    [SerializeField] private AudioClip[] hitClips;
    [SerializeField] private AudioClip[] pickupClips;
    [SerializeField] private AudioClip[] enemyWindUpClips;
    [SerializeField] private AudioClip[] deathClips;
    [SerializeField] private AudioClip[] uiClickClips;
    [SerializeField] private AudioClip[] winClips;
    [SerializeField] private AudioClip[] loseClips;

    [Header("Pitch Variation")]
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;

    private const string MusicVolKey = "Audio_MusicVol";
    private const string SfxVolKey = "Audio_SfxVol";

    private AudioSource activeMusicSource;
    private Coroutine crossfadeRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        if (musicSourceA == null)
        {
            musicSourceA = gameObject.AddComponent<AudioSource>();
            musicSourceA.loop = true;
            musicSourceA.playOnAwake = false;
        }

        if (musicSourceB == null)
        {
            musicSourceB = gameObject.AddComponent<AudioSource>();
            musicSourceB.loop = true;
            musicSourceB.playOnAwake = false;
        }

        activeMusicSource = musicSourceA;
    }

    private void Start()
    {
        float savedMusic = PlayerPrefs.GetFloat(MusicVolKey, 0.8f);
        float savedSfx = PlayerPrefs.GetFloat(SfxVolKey, 0.8f);
        SetMusicVolume(savedMusic);
        SetSfxVolume(savedSfx);

        if (levelMusic != null)
        {
            PlayLevelMusic();
        }
    }

    public void PlayJumpOrMove() => PlayVariedSfx(jumpMoveClips);
    public void PlayHit() => PlayVariedSfx(hitClips);
    public void PlayPickup() => PlayVariedSfx(pickupClips);
    public void PlayEnemyWindUp() => PlayVariedSfx(enemyWindUpClips);
    public void PlayDeath() => PlayVariedSfx(deathClips);
    public void PlayUiClick() => PlayVariedSfx(uiClickClips);
    public void PlayWin() => PlayVariedSfx(winClips);
    public void PlayLose() => PlayVariedSfx(loseClips);

    private void PlayVariedSfx(AudioClip[] clips)
    {
        if (sfxSource == null || clips == null || clips.Length == 0 || PlayerPrefs.GetInt("sfx_muted", 0) == 1) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;

        float previousPitch = sfxSource.pitch;
        sfxSource.pitch = Random.Range(minPitch, maxPitch);
        sfxSource.PlayOneShot(clip);
        sfxSource.pitch = previousPitch;
    }

    public void PlayMenuMusic() => CrossfadeTo(menuMusic);
    public void PlayLevelMusic() => CrossfadeTo(levelMusic);

    public void CrossfadeTo(AudioClip newClip)
    {
        if (ElementalMusicPlayer.IsActive) return;
        if (newClip == null) return;
        if (activeMusicSource != null && activeMusicSource.clip == newClip && activeMusicSource.isPlaying)
        {
            return;
        }

        if (crossfadeRoutine != null)
        {
            StopCoroutine(crossfadeRoutine);
        }
        crossfadeRoutine = StartCoroutine(CrossfadeCoroutine(newClip));
    }

    private IEnumerator CrossfadeCoroutine(AudioClip newClip)
    {
        AudioSource oldSource = activeMusicSource;
        AudioSource nextSource = (activeMusicSource == musicSourceA) ? musicSourceB : musicSourceA;

        nextSource.clip = newClip;
        nextSource.volume = 0f;
        nextSource.Play();

        float startVol = oldSource != null ? oldSource.volume : 1f;
        float timer = 0f;

        while (timer < crossfadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(timer / crossfadeDuration);

            if (oldSource != null)
            {
                oldSource.volume = Mathf.Lerp(startVol, 0f, t);
            }
            nextSource.volume = Mathf.Lerp(0f, 1f, t);

            yield return null;
        }

        if (oldSource != null)
        {
            oldSource.Stop();
            oldSource.volume = 0f;
        }
        nextSource.volume = 1f;
        activeMusicSource = nextSource;
    }

    public void SetPausedAudio(bool isPaused)
    {
        if (isPaused && pausedSnapshot != null)
        {
            pausedSnapshot.TransitionTo(snapshotTransitionTime);
        }
        else if (!isPaused && normalSnapshot != null)
        {
            normalSnapshot.TransitionTo(snapshotTransitionTime);
        }
    }

    public void SetMusicVolume(float sliderValue)
    {
        float clamped = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float dB = Mathf.Log10(clamped) * 20f;
        if (mixer != null)
        {
            mixer.SetFloat(musicVolumeParam, dB);
        }
        PlayerPrefs.SetFloat(MusicVolKey, clamped);
        PlayerPrefs.Save();
    }

    public void SetSfxVolume(float sliderValue)
    {
        float volume = Mathf.Clamp01(sliderValue);
        PlayerPrefs.SetFloat(SfxVolKey, volume);
        ApplySfxVolume();
        PlayerPrefs.Save();
    }

    public void SetSfxMuted(bool muted)
    {
        PlayerPrefs.SetInt("sfx_muted", muted ? 1 : 0);
        ApplySfxVolume();
        PlayerPrefs.Save();
    }

    private void ApplySfxVolume()
    {
        float volume = PlayerPrefs.GetInt("sfx_muted", 0) == 1 ? 0f : GetSavedSfxVolume();
        if (mixer != null) mixer.SetFloat(sfxVolumeParam, Mathf.Log10(Mathf.Max(0.0001f, volume)) * 20f);
    }

    public float GetSavedMusicVolume() => PlayerPrefs.GetFloat(MusicVolKey, 0.8f);
    public float GetSavedSfxVolume() => PlayerPrefs.GetFloat(SfxVolKey, 0.8f);
}