using System.Collections.Generic;
using UnityEngine;

// Base class for things in the world the player can click (the monkey, power-ups).
// It uses the sprite's bounds, so no colliders or physics are needed.
public abstract class ClickTarget : MonoBehaviour
{
    static readonly List<ClickTarget> all = new List<ClickTarget>();

    [Tooltip("Extra clickable space around the sprite, in world units (0.05 = 5 px)")]
    public float clickPadding = 0.05f;

    protected SpriteRenderer spriteRenderer;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected virtual void OnEnable()
    {
        if (!all.Contains(this)) all.Add(this);
    }

    protected virtual void OnDisable()
    {
        all.Remove(this);
    }

    // Override to make something temporarily unclickable
    protected virtual bool CanBeClicked { get { return true; } }

    // What happens when the player clicks it
    protected abstract void OnClicked();

    bool Contains(Vector2 worldPoint)
    {
        if (spriteRenderer == null || !spriteRenderer.enabled) return false;

        Bounds b = spriteRenderer.bounds;
        return worldPoint.x >= b.min.x - clickPadding && worldPoint.x <= b.max.x + clickPadding
            && worldPoint.y >= b.min.y - clickPadding && worldPoint.y <= b.max.y + clickPadding;
    }

    // The clickable thing under the mouse, or null
    public static ClickTarget UnderPointer()
    {
        Camera cam = Camera.main;
        if (cam == null) return null;

        Vector2 screen = PlayerInput.PointerPosition;
        Vector3 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 10f));

        for (int i = all.Count - 1; i >= 0; i--)
        {
            ClickTarget target = all[i];
            if (target == null) { all.RemoveAt(i); continue; }

            if (target.isActiveAndEnabled && target.CanBeClicked && target.Contains(world))
                return target;
        }

        return null;
    }

    public static bool AnyUnderPointer()
    {
        return UnderPointer() != null;
    }

    // Call once per frame: clicks whatever is under the mouse on the frame the button goes down
    public static void ProcessClicks()
    {
        if (!PlayerInput.AllowMouse || !PlayerInput.PointerPressedThisFrame) return;

        ClickTarget target = UnderPointer();
        if (target == null) return;

        PlayerInput.BlockMouseUntilRelease();   // this click was for the target, not for holding in a laugh
        target.OnClicked();
    }
}
