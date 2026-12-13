using System.Collections;
using UnityEngine;

public class LevelExitDoor : MonoBehaviour
{
    [SerializeField] private int fallbackRequiredScrolls = 3;
    [SerializeField] private int nextLevelIndex = 1; // индекс следующего LevelData (0 = первый, 1 = второй и т.д.)
    [SerializeField] private Transform nextLevelSpawnPoint; // точка появления игрока на следующем уровне

    [Header("Particles")]
    [SerializeField] private ParticleSystem winParticlesPrefab;
    [SerializeField] private float winTransitionDelay = 0.5f;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
        {
            int requiredScrolls = fallbackRequiredScrolls;
            int collected = 0;

            if (LevelManager.Instance != null)
            {
                requiredScrolls = LevelManager.Instance.GetRequiredScrolls();
                collected = LevelManager.Instance.GetCollectedScrolls();
            }
            else if (GameManager.Instance != null)
            {
                collected = GameManager.Instance.Score;
            }

            if (collected < requiredScrolls)
            {
                Debug.Log($"Собрано свитков: {collected}/{requiredScrolls}. Собери все {requiredScrolls} свитка!");
                return;
            }

            triggered = true;
            SpawnParticles(winParticlesPrefab, transform.position);
            AudioManager.Instance?.PlayWin();
            StartCoroutine(ProceedToNextLevel(other));
        }
    }

    private IEnumerator ProceedToNextLevel(Collider playerCollider)
    {
        yield return new WaitForSeconds(winTransitionDelay);

        if (nextLevelIndex == 1 && LevelManager.Instance != null &&
            LevelManager.Instance.CurrentLevelNumber == 1 && AdsManager.Instance != null)
        {
            yield return AdsManager.Instance.ShowLevelTransitionAd();
        }

        if (playerCollider != null && nextLevelSpawnPoint != null)
        {
            CharacterController cc = playerCollider.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            playerCollider.transform.position = nextLevelSpawnPoint.position;

            if (cc != null) cc.enabled = true;
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.LoadLevelDataByNumber(nextLevelIndex + 1);
        }
    }

    private void SpawnParticles(ParticleSystem prefab, Vector3 position)
    {
        if (prefab == null) return;
        ParticleSystem instance = Instantiate(prefab, position, Quaternion.identity);
        instance.Play();
    }
}