using System.Collections;
using UnityEngine;

public class HitFlashEffect : MonoBehaviour
{
    [Header("Renderers")]
    [SerializeField] private Renderer[] targetRenderers;

    [Header("Flash Timing & Shader Property")]
    [SerializeField] private string flashAmountProperty = "_FlashAmount";
    [SerializeField] [Range(0.05f, 0.4f)] private float flashDuration = 0.12f;

    private MaterialPropertyBlock propertyBlock;
    private int flashAmountId;
    private Coroutine flashRoutine;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
        flashAmountId = Shader.PropertyToID(flashAmountProperty);

        if (targetRenderers == null || targetRenderers.Length == 0)
        {
            targetRenderers = GetComponentsInChildren<Renderer>();
        }

        SetFlashAmount(0f);
    }

    private void OnDisable()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }
        SetFlashAmount(0f);
    }

    private void OnDestroy()
    {
        SetFlashAmount(0f);
    }

    public void TriggerFlash(float duration = -1f)
    {
        float activeDuration = duration > 0f ? duration : flashDuration;

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashCoroutine(activeDuration));
    }

    private IEnumerator FlashCoroutine(float duration)
    {
        float elapsed = 0f;
        SetFlashAmount(1f);

        try
        {
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float currentAmount = Mathf.Lerp(1f, 0f, t);
                SetFlashAmount(currentAmount);
                yield return null;
            }
        }
        finally
        {
            flashRoutine = null;
            SetFlashAmount(0f);
        }
    }

    private void SetFlashAmount(float amount)
    {
        if (targetRenderers == null) return;

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            Renderer rend = targetRenderers[i];
            if (rend == null) continue;

            rend.GetPropertyBlock(propertyBlock);
            propertyBlock.SetFloat(flashAmountId, amount);
            rend.SetPropertyBlock(propertyBlock);
        }
    }
}