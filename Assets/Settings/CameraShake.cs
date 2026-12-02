using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Target Camera (Child of Holder)")]
    [SerializeField] private Transform targetCamera;

    [Header("Shake Defaults & Readability")]
    [SerializeField] private float defaultDuration = 0.16f;
    [SerializeField] private float defaultMagnitude = 0.18f;
    [SerializeField] private float maxMagnitude = 0.35f;
    [SerializeField] private float noiseFrequency = 28f;

    private Coroutine shakeRoutine;
    private float seedX;
    private float seedY;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ResolveTargetCamera();
        seedX = Random.Range(0f, 100f);
        seedY = Random.Range(0f, 100f);
        ResetPosition();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        ResetPosition();
    }

    private void OnDisable()
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }
        ResetPosition();
    }

    public void Shake(float duration = -1f, float magnitude = -1f)
    {
        ResolveTargetCamera();
        if (targetCamera == null) return;

        float targetDuration = duration > 0f ? duration : defaultDuration;
        float targetMagnitude = magnitude > 0f ? magnitude : defaultMagnitude;
        targetMagnitude = Mathf.Clamp(targetMagnitude, 0f, maxMagnitude);

        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
        }

        shakeRoutine = StartCoroutine(ShakeCoroutine(targetDuration, targetMagnitude));
    }

    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        try
        {
            while (elapsed < duration)
            {
                if (targetCamera == null) yield break;

                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                float damping = 1f - progress;

                float sampleTime = elapsed * noiseFrequency;
                float offsetX = (Mathf.PerlinNoise(seedX, sampleTime) * 2f - 1f) * magnitude * damping;
                float offsetY = (Mathf.PerlinNoise(seedY, sampleTime) * 2f - 1f) * magnitude * damping;

                targetCamera.localPosition = new Vector3(offsetX, offsetY, 0f);
                yield return null;
            }
        }
        finally
        {
            shakeRoutine = null;
            ResetPosition();
        }
    }

    public void ResetPosition()
    {
        if (targetCamera != null)
        {
            targetCamera.localPosition = Vector3.zero;
        }
    }

    private void ResolveTargetCamera()
    {
        if (targetCamera != null) return;

        Camera childCamera = GetComponentInChildren<Camera>();
        if (childCamera != null)
        {
            targetCamera = childCamera.transform;
        }
    }
}