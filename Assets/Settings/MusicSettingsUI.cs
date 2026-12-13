using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MusicSettingsUI : MonoBehaviour
{
    private const string MusicVolumeKey = "music_volume";
    private const string MusicMutedKey = "music_muted";

    [Header("UI Elements")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Button toggleButton;
    [SerializeField] private TextMeshProUGUI toggleButtonLabel;

    [Header("Audio Source (Optional)")]
    [Tooltip("Если перетащить сюда AudioSource музыки — громкость будет менять именно у него. Если оставить пустым, скрипт попробует найти музыку через AudioManager или AudioListener.")]
    [SerializeField] private AudioSource musicSource;

    private float currentVolume = 0.8f;
    private bool isMuted = false;
    private bool isSyncingUI = false;

    public void BindMenuMusicSource(AudioSource source)
    {
        // Awake may have applied the legacy global-volume fallback already.
        if (musicSource == null) AudioListener.volume = 1f;
        if (musicSource != null && musicSource != source) musicSource.Stop();
        musicSource = source;
        ApplyAudioState();
    }

    private void Awake()
    {
        currentVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
        isMuted = PlayerPrefs.GetInt(MusicMutedKey, 0) == 1;

        if (musicSource == null && !ElementalMusicPlayer.IsActive && AudioManager.Instance != null)
        {
            // Если в AudioManager есть поле/компонент AudioSource, можно назначить его напрямую в Inspector
            musicSource = AudioManager.Instance.GetComponent<AudioSource>();
        }

        SyncUI();
        ApplyAudioState();
    }

    private void OnEnable()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
        }

        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(OnToggleMusicClicked);
        }
    }

    private void OnDisable()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(OnVolumeSliderChanged);
        }

        if (toggleButton != null)
        {
            toggleButton.onClick.RemoveListener(OnToggleMusicClicked);
        }
    }

    private void OnVolumeSliderChanged(float value)
    {
        if (isSyncingUI) return;

        currentVolume = Mathf.Clamp01(value);

        // Если игрок двигает ползунок вверх из состояния Mute — автоматически включаем музыку
        if (currentVolume > 0.001f && isMuted)
        {
            isMuted = false;
            PlayerPrefs.SetInt(MusicMutedKey, 0);
        }

        PlayerPrefs.SetFloat(MusicVolumeKey, currentVolume);
        PlayerPrefs.Save();

        UpdateToggleLabel();
        ApplyAudioState();
    }

    private void OnToggleMusicClicked()
    {
        isMuted = !isMuted;

        // Если включаем музыку, а ползунок стоял на нуле — ставим комфортное значение по умолчанию
        if (!isMuted && currentVolume <= 0.001f)
        {
            currentVolume = 0.8f;
            PlayerPrefs.SetFloat(MusicVolumeKey, currentVolume);
            SyncUI();
        }

        PlayerPrefs.SetInt(MusicMutedKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();

        UpdateToggleLabel();
        ApplyAudioState();
    }

    private void SyncUI()
    {
        isSyncingUI = true;
        if (volumeSlider != null)
        {
            volumeSlider.value = currentVolume;
        }
        isSyncingUI = false;

        UpdateToggleLabel();
    }

    private void UpdateToggleLabel()
    {
        if (toggleButtonLabel == null) return;
        var localized = toggleButtonLabel.GetComponent<LocalizedGameText>();
        if (localized != null) localized.SetKey(isMuted ? "music_off" : "music_on");
        else toggleButtonLabel.text = isMuted ? "Music: OFF" : "Music: ON";
    }

    private void ApplyAudioState()
    {
        float effectiveVolume = isMuted ? 0f : currentVolume;

        if (musicSource != null)
        {
            musicSource.volume = effectiveVolume;
            if (!isMuted && !musicSource.isPlaying && musicSource.clip != null)
            {
                musicSource.Play();
            }
        }
        else
        {
            // Запасной вариант, если отдельный AudioSource музыки не назначен
            AudioListener.volume = effectiveVolume;
        }
    }
}
