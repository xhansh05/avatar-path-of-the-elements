using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public PlayerController playerController;
    private RectTransform background;
    private int? activePointer;

    private void Awake()
    {
        background = GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointer.HasValue) return;
        activePointer = eventData.pointerId;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (activePointer != eventData.pointerId || playerController == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out Vector2 point)) return;

        Rect rect = background.rect;
        float radius = Mathf.Min(rect.width, rect.height) * 0.32f;
        if (radius <= 0f) return;

        Vector2 input = Vector2.ClampMagnitude((point - rect.center) / radius, 1f);
        if (input.sqrMagnitude < 0.01f) input = Vector2.zero;
        playerController.SetMobileInput(input.x, input.y);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (activePointer == eventData.pointerId) Release();
    }

    private void OnDisable() => Release();

    private void Release()
    {
        if (!activePointer.HasValue) return;
        activePointer = null;
        if (playerController != null) playerController.SetMobileInput(0f, 0f);
    }
}
