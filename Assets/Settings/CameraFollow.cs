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

    public bool FollowThirdLevel()
    {
        if (LevelManager.Instance == null || LevelManager.Instance.CurrentLevelNumber != 3 ||
            !player.TryGetComponent<PlayerController>(out var controller)) return false;

        // Ignore animation root rotation when placing the rear camera.
        player.rotation = controller.ThirdLevelHeading;
        Vector3 rear = player.rotation * new Vector3(0f, 3.4f, -5f);
        transform.SetPositionAndRotation(player.position + rear,
            Quaternion.LookRotation(Vector3.up * lookAtHeight - rear));
        return true;
    }

    void LateUpdate()
    {
        if (player == null || FollowThirdLevel()) return;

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
