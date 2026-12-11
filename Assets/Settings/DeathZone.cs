using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [Header("Respawn")]
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private int fallDamage = 1;
    [SerializeField] private string playerTag = "Player";

    private Vector3 fallbackPos;
    private Quaternion fallbackRot;

    private void Start()
    {
        if (respawnPoint != null)
        {
            fallbackPos = respawnPoint.position;
            fallbackRot = respawnPoint.rotation;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag) && !other.transform.root.CompareTag(playerTag))
            return;

        Transform playerRoot = other.transform.root;
        Vector3 targetPos = respawnPoint != null ? respawnPoint.position : fallbackPos;
        Quaternion targetRot = respawnPoint != null ? respawnPoint.rotation : fallbackRot;

        PlayerHealth health = playerRoot.GetComponent<PlayerHealth>();
        if (health == null)
        {
            health = playerRoot.GetComponentInChildren<PlayerHealth>();
        }

        if (health != null)
        {
            health.TakeDamageAndRespawn(fallDamage, targetPos, targetRot);
            return;
        }

        // Если PlayerHealth не найден, просто возвращаем игрока на место
        CharacterController cc = playerRoot.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Rigidbody rb = playerRoot.GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        playerRoot.SetPositionAndRotation(targetPos, targetRot);

        if (cc != null) cc.enabled = true;
    }
}