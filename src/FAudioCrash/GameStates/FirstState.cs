using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FAudioCrash.GameStates;

public class FirstState : GameState
{
    private bool _isDisposed;

    public FirstState(Game game) : base(game)
    {
    }

    public override void Initialize()
    {
        // First initialize Engine game state.
        base.Initialize();

        Game.IsMouseVisible = true;
    }

    public override void LoadContent()
    {
    }

    public override void HandleInput()
    {
        // Handle your input here. This method is run before Update().
        InputManager.Update();
    }

    public override void Update(GameTime gameTime)
    {
        // Do your update logic here.
        if (InputManager.IsKeyHeld(Keys.Escape))
        {
            Game.Exit();
        }
        else if (InputManager.IsKeyPressed(Keys.Enter))
        {
            SwitchState(new SecondState(Game));
        }
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        // Draw your game here.
        Game.GraphicsDevice.Clear(Color.DarkSlateGray);
    }

    public override void OnClientSizeChanged()
    {
        // This method is run when the window size is changed.
        // You can do logic related to cameras, RenderTargets or whatever you want.
        base.OnClientSizeChanged();
    }

    public override void OnDeviceReset()
    {
        // This method is run when the device restets (applying graphics settings for example).
        // You can do logic related to cameras, RenderTargets or whatever you want.
        base.OnDeviceReset();
    }

    protected override void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            if (disposing)
            {
                // Dispose your things here.
            }
        }

        // Dispose base GameState
        base.Dispose(disposing);
    }
}
