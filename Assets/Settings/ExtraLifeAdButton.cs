using GoogleMobileAds.Common;
using UnityEngine;
using UnityEngine.UI;

public class ExtraLifeAdButton : MonoBehaviour
{
    [SerializeField] private Button extraLifeButton;
    [SerializeField] private int extraLivesAmount = 1;

    private void OnEnable()
    {
        if (extraLifeButton == null)
        {
            extraLifeButton = GetComponent<Button>();
        }

        if (AdsManager.Instance != null)
        {
            AdsManager.Instance.OnRewardedAvailabilityChanged += RefreshButtonState;
        }

        RefreshButtonState();
    }

    private void OnDisable()
    {
        if (AdsManager.Instance != null)
        {
            AdsManager.Instance.OnRewardedAvailabilityChanged -= RefreshButtonState;
        }
    }

    public void RefreshButtonState()
    {
        MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            bool canShow = AdsManager.Instance != null && AdsManager.Instance.IsRewardedReady;
            if (extraLifeButton != null)
            {
                extraLifeButton.gameObject.SetActive(canShow);
                extraLifeButton.interactable = canShow;
            }
        });
    }

    public void OnClickWatchAdForLife()
    {
        if (AdsManager.Instance == null || !AdsManager.Instance.IsRewardedReady)
        {
            RefreshButtonState();
            return;
        }

        if (extraLifeButton != null)
        {
            extraLifeButton.interactable = false;
        }

        AdsManager.Instance.ShowRewardedForExtraLife(() =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                PlayerHealth playerHealth = FindFirstObjectByType<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.GrantExtraLifeFromAd(extraLivesAmount);
                }
                RefreshButtonState();
            });
        });
    }
}