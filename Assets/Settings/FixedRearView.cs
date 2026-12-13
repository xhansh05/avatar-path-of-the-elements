using UnityEngine;
using UnityEngine.SceneManagement;

// Keep the existing camera rig and its fixed offset. Align the animated
// character with that view without changing the scene or the imported model.
[DefaultExecutionOrder(500)]
public sealed class FixedRearView : MonoBehaviour
{
    private Transform player;
    private Transform hips;
    private Transform left;
    private Transform right;
    private CameraFollow rig;
    private float originalYaw;
    private int appliedLevel;
    private Quaternion facing;
    private Vector3 rearOffset;
    private Quaternion viewRotation;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= Attach;
        SceneManager.sceneLoaded += Attach;
    }

    private static void Attach(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "GameScene") return;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            CameraFollow rig = root.GetComponent<CameraFollow>();
            if (!rig || !rig.enabled || !rig.player || root.GetComponent<FixedRearView>()) continue;
            if (!rig.player.TryGetComponent(out PlayerController controller)) continue;

            var view = root.AddComponent<FixedRearView>();
            // Only one component should drive the camera and heading at a time.
            rig.enabled = false;
            controller.FacingLocked = true;
            view.player = controller.transform;
            view.rig = rig;
            view.originalYaw = view.player.eulerAngles.y;

            if (view.player.TryGetComponent(out Animator animator) && animator.isHuman)
            {
                view.left = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
                view.right = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
                view.hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            }
        }
    }

    private void ApplyLevelHeading()
    {
        // Portals change levels without reloading GameScene.
        int level = SaveSystem.Instance?.Data?.selectedLevel ?? 1;
        if (level == appliedLevel) return;
        appliedLevel = level;

        float yaw = level == 1 || level == 2 ? originalYaw : originalYaw + 180f;
        facing = Quaternion.Euler(0f, yaw, 0f);
        rearOffset = facing * new Vector3(0f, rig.offset.y, -Mathf.Abs(rig.offset.z));
        viewRotation = Quaternion.LookRotation(Vector3.up * rig.lookAtHeight - rearOffset);
    }

    private void Start()
    {
        // Apply after LevelStartLoader places the player, before the first movement input.
        ApplyLevelHeading();
        if (player) player.rotation = facing;
    }

    private void LateUpdate()
    {
        if (!player) return;

        ApplyLevelHeading();
        if (!rig.FollowThirdLevel())
        {
            player.rotation = facing;
            transform.SetPositionAndRotation(player.position + rearOffset, viewRotation);
        }

        // Measure the current pose so paused animation never accumulates a correction.
        if (!left || !right || !hips) return;
        Vector3 forward = Vector3.Cross(right.position - left.position, Vector3.up);
        if (forward.sqrMagnitude < 0.0001f) return;
        float angle = Vector3.SignedAngle(forward, player.forward, Vector3.up);
        float correction = 90f * Mathf.Round(angle / 90f);
        if (Mathf.Abs(angle - correction) < 25f && correction != 0f)
            hips.rotation = Quaternion.AngleAxis(correction, Vector3.up) * hips.rotation;
    }
}
