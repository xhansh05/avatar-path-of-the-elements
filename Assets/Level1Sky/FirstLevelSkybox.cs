using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class FirstLevelSkybox : MonoBehaviour
{
    [SerializeField] private Material skyMaterial;
    private Skybox sky;

    private void Awake()
    {
        sky = gameObject.AddComponent<Skybox>();
        sky.material = skyMaterial;
        sky.enabled = false;
    }

    private void LateUpdate()
    {
        var levels = LevelManager.Instance;
        sky.enabled = levels != null && levels.CurrentLevelNumber == 1;
    }

    private void OnDisable()
    {
        if (sky != null) sky.enabled = false;
    }
}
