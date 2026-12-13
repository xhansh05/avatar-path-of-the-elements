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
    [SerializeField] private float deathPanelDelay = 0.6f;

    private int currentHealth;
    private float invulnTimer = 0f;
    private bool isDead = false;
    private Coroutine defeatRoutine;
    private Pose? revivePoint;

    public int CurrentHealth => currentHealth;
    public bool IsDead => isDead;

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
        ApplyDamage(damage, respawnAfterHit: false, Vector3.zero, Quaternion.identity);
    }

    public void TakeDamageAndRespawn(int damage, Vector3 respawnPos, Quaternion respawnRot)
    {
        ApplyDamage(damage, respawnAfterHit: true, respawnPos, respawnRot);
    }

    private void ApplyDamage(int damage, bool respawnAfterHit, Vector3 respawnPos, Quaternion respawnRot)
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
            revivePoint = respawnAfterHit ? new Pose(respawnPos, respawnRot) : (Pose?)null;
            SpawnParticles(deathParticlesPrefab, spawnPos);
            cameraShake?.Shake(shakeDuration * 1.4f, shakeMagnitude * 1.3f);
            AudioManager.Instance?.PlayDeath();

            if (defeatRoutine != null) StopCoroutine(defeatRoutine);
            defeatRoutine = StartCoroutine(OpenDefeatPanelAfterDelay());
        }
        else
        {
            if (respawnAfterHit)
            {
                RespawnAt(respawnPos, respawnRot);
            }

            SpawnParticles(hitParticlesPrefab, spawnPos);
            cameraShake?.Shake(shakeDuration, shakeMagnitude);
            JuiceController.Instance?.TriggerHitStop(hitStopDuration);
            AudioManager.Instance?.PlayHit();
        }
    }

    // Вызывается ТОЛЬКО из коллбэка Rewarded Show(reward => ...) после полного просмотра рекламы
    public void GrantExtraLifeFromAd(int amount = 1)
    {
        if (!isDead || amount <= 0) return;

        if (defeatRoutine != null)
        {
            StopCoroutine(defeatRoutine);
            defeatRoutine = null;
        }

        if (revivePoint.HasValue)
        {
            RespawnAt(revivePoint.Value.position, revivePoint.Value.rotation);
            revivePoint = null;
        }
        isDead = false;
        currentHealth = Mathf.Clamp(currentHealth + amount, 1, maxHealth);
        invulnTimer = invulnerabilityTime * 1.5f;
        UpdateHeartsUI();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.HideDefeatPanelAndResume();
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    public void RespawnAt(Vector3 pos, Quaternion rot)
    {
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        transform.SetPositionAndRotation(pos, rot);

        if (cc != null) cc.enabled = true;
    }

    private IEnumerator OpenDefeatPanelAfterDelay()
    {
        yield return new WaitForSecondsRealtime(deathPanelDelay);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowDefeatPanel();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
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