using UnityEngine;

public class PrivacyPolicyButton : MonoBehaviour
{
    [SerializeField] private string privacyPolicyUrl = "https://xhansh05.github.io/privacy-policy/";

    public void OpenPrivacyPolicy()
    {
        if (!string.IsNullOrWhiteSpace(privacyPolicyUrl))
        {
            Application.OpenURL(privacyPolicyUrl.Trim());
        }
    }
}