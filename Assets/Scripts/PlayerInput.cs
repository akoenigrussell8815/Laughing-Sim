using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// One place to ask "is the player holding in their laugh?" and to read the mouse.
// Holding the spacebar or (for now) the left mouse button both count.
// Works whether your project uses the new Input System (Unity 6 default) or the old Input Manager.
public static class PlayerInput
{
    // Set to false to go back to spacebar only
    public static bool AllowMouse = true;

    // Pacifier power-up: until this Time.time the player is safe without holding anything
    public static float PacifierUntil = -1f;

    // True after a click that started on a monkey or power-up, until the button is released,
    // so collecting something doesn't also count as holding in a laugh
    static bool mouseBlocked;

    public static bool PacifierActive { get { return Time.time < PacifierUntil; } }
    public static float PacifierSecondsLeft { get { return Mathf.Max(0f, PacifierUntil - Time.time); } }

    // The player is physically holding space or the mouse button
    public static bool LaughHeld
    {
        get
        {
            bool click = false;

            if (AllowMouse)
            {
                bool down = PointerHeld;

                if (!down) mouseBlocked = false;
                else if (PointerPressedThisFrame && ClickTarget.AnyUnderPointer()) mouseBlocked = true;

                click = down && !mouseBlocked;
            }

            return SpaceHeld || click;
        }
    }

    // The watcher can't catch the player: holding, or sucking on a pacifier
    public static bool IsSafe { get { return LaughHeld || PacifierActive; } }

    public static bool SpaceHeld
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
#else
            return Input.GetKey(KeyCode.Space);
#endif
        }
    }

    public static bool PointerHeld
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.isPressed;
#else
            return Input.GetMouseButton(0);
#endif
        }
    }

    public static bool PointerPressedThisFrame
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(0);
#endif
        }
    }

    // Mouse position in screen pixels
    public static Vector2 PointerPosition
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
            return Input.mousePosition;
#endif
        }
    }

    public static bool PausePressedThisFrame
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }
    }

    // The current click was used on something else, so it doesn't count as holding
    public static void BlockMouseUntilRelease()
    {
        mouseBlocked = true;
    }

    // Called when a level starts so nothing carries over from the last one
    public static void ResetState()
    {
        PacifierUntil = -1f;
        mouseBlocked = false;
    }
}
