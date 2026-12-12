using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    [Header("Смещение камеры (сзади и выше)")]
    public Vector3 offset = new Vector3(0f, 2.5f, -4.5f);

    [Header("Опционально: поворот при взгляде на игрока")]
    public bool lookAtPlayer = true;
    public float lookAtHeight = 1.5f;

    private Vector3 fixedOffset;

    void Start()
    {
        if (player == null) return;

        // Capture the starting view once. Only translation follows the player.
        fixedOffset = player.rotation * offset;
        if (lookAtPlayer)
            transform.rotation = Quaternion.LookRotation(Vector3.up * lookAtHeight - fixedOffset);
    }

    void LateUpdate()
    {
        if (player != null)
            transform.position = player.position + fixedOffset;
    }
}
