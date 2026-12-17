using UnityEngine;

// Unity's legacy keyboard plus one touch snapshot shared by every Update this frame.
public static class VirtualKeys
{
    private static int held;
    private static int pressed;
    private static int previouslyHeld;

    public static bool TouchEnabled { get; private set; }
    public static bool Suspended { get; internal set; }

    internal static void SetTouchState(bool enabled, int heldKeys, int newPresses)
    {
        TouchEnabled = enabled;
        previouslyHeld = enabled ? held : 0;
        held = heldKeys;
        pressed = newPresses;
    }

    // In touch mode only the template's virtual keys should advance the intro.
    // Unity can also report the iOS permission tap as a mouse button. A physical
    // keydown switches the template back to keyboard mode before this frame.
    public static bool AnyKey => !Suspended && (TouchEnabled ? (held | pressed) != 0 : Input.anyKey);
    public static bool AnyKeyDown => !Suspended && (TouchEnabled ? pressed != 0 : Input.anyKeyDown);

    public static bool GetKey(KeyCode key)
    {
        return !Suspended && (Input.GetKey(key) || (held & Bit(key)) != 0);
    }

    public static bool GetKeyDown(KeyCode key)
    {
        if (Suspended && key != KeyCode.Escape)
            return false;

        // A second source pressing an already held key isn't another jump.
        int bit = Bit(key);
        bool keyboardDown = Input.GetKeyDown(key);
        bool touchDown = (pressed & bit) != 0;
        return (keyboardDown && (previouslyHeld & bit) == 0)
            || (touchDown && (keyboardDown || !Input.GetKey(key)));
    }

    // Matches the data-key values in WebGLTemplates/Mobile/index.html.
    private static int Bit(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.A:          return 1;
            case KeyCode.D:          return 2;
            case KeyCode.LeftArrow:  return 4;
            case KeyCode.RightArrow: return 8;
            case KeyCode.W:          return 16;
            case KeyCode.Space:      return 32;
            case KeyCode.Escape:     return 64;
            default:                 return 0;
        }
    }
}
