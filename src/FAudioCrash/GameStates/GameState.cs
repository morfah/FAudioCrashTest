using FAudioCrash.Managers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Serilog;

namespace FAudioCrash.GameStates
{
    public abstract class GameState : IDisposable
    {
        private bool _isDisposed;

        protected GameState(Game game)
        {
#if DEBUG
            BasePath = Path.Combine(
                Directory.GetParent(Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory)!)!.Parent!.Parent!.FullName);
#else
            BasePath = ".";
#endif
            Game = game;

            // We need a content manager per GameState because we can unload content that the next GameState wants to load.
            var contentManager = new ContentManager(game.Services, game.Content.RootDirectory);
            AudioManager = new AudioManager(contentManager);
            InputManager = new InputManager();
        }

        public Game Game { get; }

        public AudioManager AudioManager { get; private set; }

        public string BasePath { get; }

        public InputManager InputManager { get; private set; }

        public event EventHandler<GameState>? OnStateSwitched;

        public virtual void Initialize()
        {
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public abstract void LoadContent();

        public virtual void UnloadContent()
        {
            Game.Content.Unload();
        }

        /// <summary>
        /// HandleInput is called before Update.
        /// </summary>
        public abstract void HandleInput();

        public abstract void Update(GameTime gameTime);

        public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);

        /// <summary>
        /// Handles logic that should occur when the client window size changes.
        /// </summary>
        /// <remarks>Override this method in a derived class to implement custom behavior when the window
        /// size is modified. The default implementation logs the size change event.</remarks>
        public virtual void OnClientSizeChanged()
        {
            Log.Logger.Information("Window changed size.");
        }

        public virtual void OnDeviceCreated()
        {
            Log.Logger.Information("Graphics device created.");
        }

        public virtual void OnDeviceReset()
        {
            Log.Logger.Information("Graphics device reset.");
        }

        /// <summary>
        /// Handles changes to the display orientation.
        /// </summary>
        /// <remarks>Override this method to implement custom behavior when the display orientation
        /// changes. The default implementation logs the orientation change event.</remarks>
        public virtual void OnOrientationChanged()
        {
            Log.Logger.Information("Display orientation changed.");
        }

        /// <summary>
        /// Handles the event when the window is moved to a different display device.
        /// </summary>
        /// <remarks>Override this method to implement custom behavior when the screen device name
        /// changes, such as updating display-specific settings or resources.</remarks>
        public virtual void OnScreenDeviceNameChanged()
        {
            Log.Logger.Information("Window moved to a different display.");
        }

        /// <summary>
        /// Called when the game gains focus.
        /// </summary>
        public virtual void OnGameGainsFocus()
        {
            Log.Logger.Information("Game gained focus.");
        }

        /// <summary>
        /// Called when the game loses focus.
        /// </summary>
        public virtual void OnGameLosesFocus()
        {
            Log.Logger.Information("Game lost focus.");
        }

        /// <summary>
        /// Called when the game is unloading content.
        /// </summary>
        public virtual void OnGameIsBeingDisposed()
        {
            Log.Logger.Information("Cleaning up.");
        }

        /// <summary>
        /// Called when the game is exiting.
        /// </summary>
        public virtual void OnGameIsExiting()
        {
            Log.Logger.Information("Exiting.");
        }

        public void SwitchState(GameState gameState)
        {
            OnStateSwitched?.Invoke(this, gameState);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_isDisposed)
            {
                _isDisposed = true;

                if (disposing)
                {
                    AudioManager.Dispose();
                }
            }
        }
    }
}
