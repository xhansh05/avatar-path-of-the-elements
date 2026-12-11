using GoogleMobileAds.Api;
using UnityEngine;

public class MainMenuBannerController : MonoBehaviour
{
    [SerializeField] private AdPosition menuBannerPosition = AdPosition.Bottom;

    private void Start()
    {
        AdsManager.Instance?.ShowBannerOnMenuOrResults(menuBannerPosition);
    }

    public void OnPlayLevelButtonClicked()
    {
        // Обязательно уничтожаем баннер при старте уровня
        AdsManager.Instance?.DestroyBanner();
    }

    private void OnDestroy()
    {
        AdsManager.Instance?.DestroyBanner();
    }
}