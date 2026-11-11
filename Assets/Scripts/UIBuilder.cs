using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

// Small helpers for building UI from code. The end screens, pause menu and level HUD use these,
// so those don't have to be set up by hand in every scene. All sizes are in 1920 x 1080 units
// and scale with the window.
public static class UIBuilder
{
    public static readonly Color Dim = new Color(0f, 0f, 0f, 0.75f);
    public static readonly Color ButtonColor = new Color(1f, 1f, 1f, 1f);
    public static readonly Color ButtonText = new Color(0.16f, 0.14f, 0.2f, 1f);

    // A full-screen overlay canvas. Higher sorting orders draw on top.
    public static Canvas CreateCanvas(string name, int sortingOrder)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));

        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        go.AddComponent<GraphicRaycaster>();

        EnsureEventSystem();
        return canvas;
    }

    // Buttons need an EventSystem in the scene. This adds one only if there isn't one already.
    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;

        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        go.AddComponent<InputSystemUIInputModule>();
#else
        go.AddComponent<StandaloneInputModule>();
#endif
    }

    // An empty rectangle. The anchor is a point on the parent (0,0 = bottom-left, 1,1 = top-right)
    // and the position is measured from that point.
    public static RectTransform CreateRect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    // A rectangle that always fills its parent
    public static RectTransform CreateStretch(Transform parent, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    // A full-screen colored panel that also blocks clicks to whatever is behind it
    public static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        RectTransform rect = CreateStretch(parent, name);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        return rect.gameObject;
    }

    public static Image CreateImage(Transform parent, string name, Sprite sprite, Color color, Vector2 anchor, Vector2 position, Vector2 size)
    {
        RectTransform rect = CreateRect(parent, name, anchor, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static TextMeshProUGUI CreateText(Transform parent, string name, string text, float fontSize, Color color,
                                             Vector2 anchor, Vector2 position, Vector2 size, TextAlignmentOptions alignment)
    {
        RectTransform rect = CreateRect(parent, name, anchor, position, size);
        return AddText(rect.gameObject, text, fontSize, color, alignment);
    }

    static TextMeshProUGUI AddText(GameObject go, string text, float fontSize, Color color, TextAlignmentOptions alignment)
    {
        TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = alignment;
        label.raycastTarget = false;
        return label;
    }

    public static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 position, Vector2 size, UnityAction onClick)
    {
        RectTransform rect = CreateRect(parent, name, anchor, position, size);

        Image image = rect.gameObject.AddComponent<Image>();
        image.color = ButtonColor;

        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        if (onClick != null) button.onClick.AddListener(onClick);

        RectTransform labelRect = CreateStretch(rect, "Text");
        AddText(labelRect.gameObject, label, Mathf.Min(56f, size.y * 0.5f), ButtonText, TextAlignmentOptions.Center);

        return button;
    }
}
