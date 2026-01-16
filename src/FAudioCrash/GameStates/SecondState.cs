using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FAudioCrash.GameStates;

public class SecondState : GameState
{
    private bool _isDisposed;

    public SecondState(Game game) : base(game)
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
        AudioManager.LoadXact(
            "Content/Win/Game1.xgs",
            ["Content/Win/Objects.xwb", "Content/Win/Pistol.xwb", "Content/Win/Player.xwb"],
            ["Content/Win/Objects.xsb", "Content/Win/Pistol.xsb", "Content/Win/Player.xsb"],
            TimeSpan.FromMilliseconds(250),
            1);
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
            SwitchState(new FirstState(Game));
        }
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        // Draw your game here.
        Game.GraphicsDevice.Clear(Color.DarkOrange);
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
                AudioManager.Dispose();
            }
        }

        // Dispose base GameState
        base.Dispose(disposing);
    }
}
