using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class FirstLevelSkybox : MonoBehaviour
{
    [SerializeField] private Material skyMaterial;
    [SerializeField] private Material secondLevelSky;
    private Skybox sky;

    private void Awake()
    {
        sky = gameObject.AddComponent<Skybox>();
        sky.enabled = false;
    }

    private void LateUpdate()
    {
        var levels = LevelManager.Instance;
        int level = levels != null ? levels.CurrentLevelNumber : 0;
        Material selected = level == 1 ? skyMaterial : level == 2 ? secondLevelSky : null;
        if (sky.material != selected)
            sky.material = selected;
        sky.enabled = selected != null;
    }

    private void OnDisable()
    {
        if (sky != null) sky.enabled = false;
    }
}
