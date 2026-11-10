using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// One place to ask "is the player laughing (holding spacebar)?"
// Works whether your project uses the new Input System (Unity 6 default) or the old Input Manager.
public static class PlayerInput
{
    public static bool LaughHeld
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
}
