using UnityEngine;
using UnityEngine.UI;

// The stone sprite has transparent padding inside its 400x200 rectangle.
// Exclude that padding from pointer hits so adjacent buttons cannot overlap.
[RequireComponent(typeof(RectTransform))]
public sealed class VisibleButtonHitArea : MonoBehaviour, ICanvasRaycastFilter
{
    [SerializeField] private Rect normalizedArea = new Rect(0.06f, 0.35f, 0.88f, 0.3f);

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        var rectTransform = (RectTransform)transform;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, screenPoint, eventCamera, out var local)) return false;
        Rect rect = rectTransform.rect;
        if (rect.width <= 0 || rect.height <= 0) return false;
        var normalized = new Vector2((local.x - rect.xMin) / rect.width,
            (local.y - rect.yMin) / rect.height);
        return normalizedArea.Contains(normalized);
    }
}
