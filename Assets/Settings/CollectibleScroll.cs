using UnityEngine;

public class CollectibleScroll : MonoBehaviour
{
    [SerializeField] private CollectibleStatsData stats;

    [Header("Particles")]
    [SerializeField] private ParticleSystem pickupParticlesPrefab;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
        {
            int value = stats != null ? stats.scrollScoreValue : 1;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(value);
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.RegisterScrollCollected(value);
            }

            SpawnParticles(pickupParticlesPrefab, transform.position);
            AudioManager.Instance?.PlayPickup();
            Destroy(gameObject);
        }
    }

    private void SpawnParticles(ParticleSystem prefab, Vector3 position)
    {
        if (prefab == null) return;
        ParticleSystem instance = Instantiate(prefab, position, Quaternion.identity);
        instance.Play();
    }
}