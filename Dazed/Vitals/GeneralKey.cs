using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Dazed.Vitals;

public readonly struct GeneralKey
{
    public readonly Keys? KeyboardKey;
    public readonly MouseButton? MouseKey;

    public GeneralKey(Keys keyboardKey) => KeyboardKey = keyboardKey;
    public GeneralKey(MouseButton button) => MouseKey = button;

    public bool IsKeyDown()
    {
        if (KeyboardKey != null)
            return Input.IsKeyDown(KeyboardKey.Value);
        else if(MouseKey != null)
            return Input.IsKeyDown(MouseKey.Value);
        Scriptorium.Error("General key has no key (either mouse or keyboard key) assigned", Input.logDom);
        return false;
    }
    public bool WasKeyJustPressed()
    {
        if (KeyboardKey != null)
            return Input.KeyJustPressed(KeyboardKey.Value);
        else if(MouseKey != null)
            return Input.KeyJustPressed(MouseKey.Value);
        Scriptorium.Error("General key has no key (either mouse or keyboard key) assigned", Input.logDom);
        return false;
    }
    public bool WasKeyReleased()
    {
        if (KeyboardKey != null)
            return Input.WasKeyReleased(KeyboardKey.Value);
        else if(MouseKey != null)
            return Input.WasKeyReleased(MouseKey.Value);
        Scriptorium.Error("General key has no key (either mouse or keyboard key) assigned", Input.logDom);
        return false;
    }
    public bool IsKeyUp()
    {
        if (KeyboardKey != null)
            return Input.IsKeyUp(KeyboardKey.Value);
        else if(MouseKey != null)
            return Input.IsKeyUp(MouseKey.Value);
        Scriptorium.Error("General key has no key (either mouse or keyboard key) assigned", Input.logDom);
        return false;
    }

    public static implicit operator GeneralKey(MouseButton button) => new(button);
    public static implicit operator GeneralKey(Keys key) => new(key);
}