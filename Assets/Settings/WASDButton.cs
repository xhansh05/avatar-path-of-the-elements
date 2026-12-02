using UnityEngine;
using UnityEngine.EventSystems;

public class WASDButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Vector2 direction = Vector2.up;

    private bool isPressed;

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        if (player != null)
        {
            player.SetButtonDirection(direction.x, direction.y, true);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Release();
    }

    private void Release()
    {
        if (!isPressed) return;
        isPressed = false;
        if (player != null)
        {
            player.SetButtonDirection(direction.x, direction.y, false);
        }
    }
}