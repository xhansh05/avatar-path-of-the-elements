using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health & Invulnerability")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invulnerabilityTime = 0.8f;
    [SerializeField] private GameObject[] heartIcons;

    [Header("Juice Feedback")]
    [SerializeField] private HitFlashEffect hitFlash;
    [SerializeField] private float flashDuration = 0.12f;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private float shakeDuration = 0.14f;
    [SerializeField] private float shakeMagnitude = 0.2f;
    [SerializeField] private float hitStopDuration = 0.045f;

    [Header("Particles")]
    [SerializeField] private ParticleSystem hitParticlesPrefab;
    [SerializeField] private ParticleSystem deathParticlesPrefab;
    [SerializeField] private float deathReloadDelay = 0.6f;

    private int currentHealth;
    private float invulnTimer = 0f;
    private bool isDead = false;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (hitFlash == null)
        {
            hitFlash = GetComponentInChildren<HitFlashEffect>();
        }

        if (cameraShake == null)
        {
            cameraShake = FindFirstObjectByType<CameraShake>();
        }

        UpdateHeartsUI();
    }

    private void Update()
    {
        if (invulnTimer > 0f)
        {
            invulnTimer -= Time.unscaledDeltaTime;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || invulnTimer > 0f) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        invulnTimer = invulnerabilityTime;
        UpdateHeartsUI();

        hitFlash?.TriggerFlash(flashDuration);

        Vector3 spawnPos = transform.position + Vector3.up;

        if (currentHealth <= 0)
        {
            isDead = true;
            SpawnParticles(deathParticlesPrefab, spawnPos);
            cameraShake?.Shake(shakeDuration * 1.4f, shakeMagnitude * 1.3f);
            AudioManager.Instance?.PlayDeath();
            StartCoroutine(ReloadSceneAfterDelay());
        }
        else
        {
            SpawnParticles(hitParticlesPrefab, spawnPos);
            cameraShake?.Shake(shakeDuration, shakeMagnitude);
            JuiceController.Instance?.TriggerHitStop(hitStopDuration);
            AudioManager.Instance?.PlayHit();
        }
    }

    private IEnumerator ReloadSceneAfterDelay()
    {
        yield return new WaitForSeconds(deathReloadDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SpawnParticles(ParticleSystem prefab, Vector3 position)
    {
        if (prefab == null) return;
        ParticleSystem instance = Instantiate(prefab, position, Quaternion.identity);
        instance.Play();
    }

    private void UpdateHeartsUI()
    {
        if (heartIcons == null) return;

        for (int i = 0; i < heartIcons.Length; i++)
        {
            if (heartIcons[i] != null)
            {
                heartIcons[i].SetActive(i < currentHealth);
            }
        }
    }
}