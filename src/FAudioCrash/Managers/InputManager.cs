using Microsoft.Xna.Framework.Input;

namespace FAudioCrash.Managers;

public sealed class InputManager
{
    private KeyboardState _keys;
    private KeyboardState _prevKeys;

    public InputManager()
    {
        _keys = Keyboard.GetState();
    }

    public void Update()
    {
        // Set prev states
        _prevKeys = _keys;

        // Current states
        _keys = Keyboard.GetState();
    }

    public bool IsKeyHeld(Keys key)
    {
        if (_keys.IsKeyDown(key))
        {
            return true;
        }

        return false;
    }

    public bool IsKeyPressed(Keys key)
    {
        if (_prevKeys.IsKeyUp(key) &&
            _keys.IsKeyDown(key))
        {
            return true;
        }

        return false;
    }

    public bool IsKeyReleased(Keys key)
    {
        if (_prevKeys.IsKeyDown(key) &&
            _keys.IsKeyUp(key))
        {
            return true;
        }

        return false;
    }
}
