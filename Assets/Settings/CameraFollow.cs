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

    private bool initialized;

    void LateUpdate()
    {
        if (player == null) return;

        // Smooth only height so turns never leave the camera beside the player.
        Vector3 desiredPosition = player.position + player.rotation * offset;
        if (initialized)
            desiredPosition.y = Mathf.Lerp(transform.position.y, desiredPosition.y, smoothSpeed * Time.deltaTime);

        transform.position = desiredPosition;
        initialized = true;

        if (lookAtPlayer)
        {
            transform.LookAt(player.position + Vector3.up * lookAtHeight);
        }
    }
}
