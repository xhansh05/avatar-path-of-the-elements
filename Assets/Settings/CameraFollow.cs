using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    [Header("Смещение камеры (сзади и выше)")]
    public Vector3 offset = new Vector3(0f, 2.5f, -4.5f);
    public float smoothSpeed = 10f;

    [Header("Опционально: поворот при взгляде на игрока")]
    public bool lookAtPlayer = true;
    public float lookAtHeight = 1.5f;

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 desiredPosition = player.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;

        if (lookAtPlayer)
        {
            // Keep screen directions stable while the player turns or the camera catches up.
            transform.rotation = Quaternion.LookRotation(Vector3.up * lookAtHeight - offset);
        }
    }
}