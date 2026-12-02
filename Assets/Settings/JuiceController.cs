using System.Collections;
using UnityEngine;

public class JuiceController : MonoBehaviour
{
    public static JuiceController Instance { get; private set; }

    [Header("Hit Stop Settings")]
    [SerializeField] private float defaultHitStopDuration = 0.05f;
    [Range(0.001f, 0.5f)]
    [SerializeField] private float hitStopTimeScale = 0.05f;

    private Coroutine hitStopRoutine;
    private bool isHitStopActive = false;
    private bool isPaused = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        RestoreTimeScaleSafe();
    }

    private void OnDisable()
    {
        if (hitStopRoutine != null)
        {
            StopCoroutine(hitStopRoutine);
            hitStopRoutine = null;
        }
        isHitStopActive = false;
        RestoreTimeScaleSafe();
    }

    public void TriggerHitStop(float duration = -1f)
    {
        if (isPaused) return;

        float targetDuration = duration > 0f ? duration : defaultHitStopDuration;

        if (hitStopRoutine != null)
        {
            StopCoroutine(hitStopRoutine);
        }

        hitStopRoutine = StartCoroutine(HitStopCoroutine(targetDuration));
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;

        if (isPaused)
        {
            if (hitStopRoutine != null)
            {
                StopCoroutine(hitStopRoutine);
                hitStopRoutine = null;
            }
            isHitStopActive = false;
            Time.timeScale = 0f;
        }
        else
        {
            isHitStopActive = false;
            Time.timeScale = 1f;
        }
    }

    private IEnumerator HitStopCoroutine(float duration)
    {
        isHitStopActive = true;
        Time.timeScale = hitStopTimeScale;

        try
        {
            yield return new WaitForSecondsRealtime(duration);
        }
        finally
        {
            isHitStopActive = false;
            hitStopRoutine = null;
            RestoreTimeScaleSafe();
        }
    }

    private void RestoreTimeScaleSafe()
    {
        if (isPaused)
        {
            Time.timeScale = 0f;
        }
        else if (!isHitStopActive || Time.timeScale != 1f)
        {
            Time.timeScale = 1f;
        }
    }
}