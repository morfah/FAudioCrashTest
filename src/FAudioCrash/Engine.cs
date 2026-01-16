using FAudioCrash.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Serilog;

namespace FAudioCrash;

public abstract class Engine : Game
{
    private readonly GraphicsDeviceManager _graphics;

    private SpriteBatch? _spriteBatch;

    protected Engine(string contentFolder, GraphicsProfile graphicsProfile)
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            IsFullScreen = false,
            SynchronizeWithVerticalRetrace = true,
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720,
            PreferMultiSampling = false,
            GraphicsProfile = graphicsProfile,
        };

        TargetElapsedTime = TimeSpan.FromMilliseconds(1000d / 60);

        IsFixedTimeStep = true;
        Window.AllowUserResizing = true;
      
        Window.ClientSizeChanged += OnClientSizeChanged;
        Window.OrientationChanged += OnOrientationChanged;
        Window.ScreenDeviceNameChanged += OnScreenDeviceNameChanged;
        Activated += OnGameGainsFocus;
        Deactivated += OnGameLosesFocus;
        Disposed += OnGameIsBeingDisposed;
        Exiting += OnGameIsExiting;
        _graphics.DeviceCreated += OnDeviceCreated;
        _graphics.DeviceReset += OnDeviceReset;


        Log.Logger.Information(
            "Target FPS {TargetFPS}. Vsync is {Vsync}.",
            Math.Round(1000 / TargetElapsedTime.TotalMilliseconds, 2),
            _graphics.SynchronizeWithVerticalRetrace);

        Content.RootDirectory = contentFolder;
    }

    protected GameState? CurrentGameState { get; set; }

    protected override void Initialize()
    {
        try
        {
            _spriteBatch = new SpriteBatch(_graphics.GraphicsDevice);

            if (CurrentGameState is null)
            {
                throw new Exception("Current game state cannot be null! You must setup your game project properly!");
            }

            CurrentGameState.OnStateSwitched += CurrentGameState_OnStateSwitched;

            base.Initialize();
        }
        catch (Exception ex)
        {
            Log.Logger.Fatal(ex, "Failed to initialize Engine!");
            Exit();
        }
    }

    protected override void LoadContent()
    {
        try
        {
            if (CurrentGameState is null)
            {
                throw new Exception("CurrentGameState cannot be null when loading content!");
            }

            CurrentGameState.LoadContent();
        }
        catch (Exception ex)
        {
            Log.Logger.Fatal(ex, "Failed to load content for current game state!");
            Exit();
        }
    }

    protected override void UnloadContent()
    {
        if (CurrentGameState is null)
        {
            throw new Exception("CurrentGameState cannot be null when unloading content!");
        }

        Log.Logger.Verbose("Unloading content and disposing current game state.");
        CurrentGameState.UnloadContent();
        CurrentGameState.Dispose();
    }

    protected override void Update(GameTime gameTime)
    {
        try
        {
            if (CurrentGameState is null)
            {
                Log.Logger.Warning("CurrentGameState should not be null when Update() is called! You should setup your project correctly!");
            }
            else
            {
                // Only handle inputs if the game is active.
                // Because FNA can detect mouse clicks even when game is alt-tabbed OR minimized.
                // You could click on buttons even if game was minified.
                // TODO: Test MonoGame behaviour.
                if (IsActive)
                {
                    CurrentGameState.HandleInput();
                }

                CurrentGameState.Update(gameTime);
            }

            base.Update(gameTime);
        }
        catch (Exception ex)
        {
            Log.Logger.Error(ex, "Error during Update logic.");
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        try
        {
            if (_spriteBatch is null || CurrentGameState is null)
            {
                Log.Logger.Warning("CurrentGameState and SpriteBatch should not be null when Draw() is called! You should setup your project correctly!");
            }
            else
            {
                CurrentGameState.Draw(gameTime, _spriteBatch);
            }

            base.Draw(gameTime);
        }
        catch (Exception ex)
        {
            // Exceptions in Draw() is almost unrecoverable, since spritebatch begin is probably called.
            // And we can't call it again.
            Log.Logger.Fatal(ex,"Error during Draw logic.");
            Exit();
        }
    }

    private void OnClientSizeChanged(object? sender, EventArgs e)
    {
        Window.ClientSizeChanged -= OnClientSizeChanged;

#if FNA || MONOGAME
        // Set preferred back buffer to ClientBounds. This fixes strange behavior on some OSes, for example Mouse cursor position not matching rendering position.
        // MonoGame on Linux for example does not resize the backbuffer automatically when the window is resized.
        // FNA handles this better, when Window.AllowUserResizing is true, it's using a resized backbuffer automatically when the window is resized.
        var rect = Window.ClientBounds;
        if (_graphics.PreferredBackBufferWidth != rect.Width ||
            _graphics.PreferredBackBufferHeight != rect.Height)
        {
            _graphics.PreferredBackBufferWidth = rect.Width;
            _graphics.PreferredBackBufferHeight = rect.Height;
            _graphics.ApplyChanges();
        }
#endif

        CurrentGameState?.OnClientSizeChanged();

        // Collect after resize. MonoGame and FNA allocates a lot when resizing for some reason.
        GC.Collect();

        Window.ClientSizeChanged += OnClientSizeChanged;
    }

    private void OnDeviceCreated(object? sender, EventArgs e)
    {
        _graphics.DeviceCreated -= OnDeviceCreated;
        CurrentGameState?.OnDeviceCreated();
        _graphics.DeviceCreated += OnDeviceCreated;
    }

    private void OnDeviceReset(object? sender, EventArgs e)
    {
        _graphics.DeviceCreated -= OnDeviceReset;
        CurrentGameState?.OnDeviceReset();
        _graphics.DeviceCreated += OnDeviceReset;
    }

    private void OnOrientationChanged(object? sender, EventArgs e)
    {
        Window.OrientationChanged -= OnOrientationChanged;
        CurrentGameState?.OnOrientationChanged();
        Window.OrientationChanged += OnOrientationChanged;
    }

    private void OnScreenDeviceNameChanged(object? sender, EventArgs e)
    {
        Window.ScreenDeviceNameChanged -= OnScreenDeviceNameChanged;
        CurrentGameState?.OnScreenDeviceNameChanged();
        Window.ScreenDeviceNameChanged += OnScreenDeviceNameChanged;
    }

    private void OnGameGainsFocus(object? sender, EventArgs e)
    {
        Activated -= OnGameGainsFocus;
        CurrentGameState?.OnGameGainsFocus();
        Activated += OnGameGainsFocus;
    }

    private void OnGameLosesFocus(object? sender, EventArgs e)
    {
        Deactivated -= OnGameLosesFocus;
        CurrentGameState?.OnGameLosesFocus();
        Deactivated += OnGameLosesFocus;
    }

    private void OnGameIsBeingDisposed(object? sender, EventArgs e)
    {
        Deactivated -= OnGameIsBeingDisposed;
        CurrentGameState?.OnGameIsBeingDisposed();
        Deactivated += OnGameIsBeingDisposed;
    }

    private void OnGameIsExiting(object? sender, EventArgs e)
    {
        Deactivated -= OnGameIsExiting;
        CurrentGameState?.OnGameIsExiting();
        Deactivated += OnGameIsExiting;
    }

    private void CurrentGameState_OnStateSwitched(object? sender, GameState e)
    {
        SwitchGameState(e);
    }

    private void SwitchGameState(GameState gameState)
    {
        Log.Logger.Information("Switching to game state {GameState}", gameState.GetType().Name);

        if (CurrentGameState != null)
        {
            CurrentGameState.OnStateSwitched -= CurrentGameState_OnStateSwitched;

            // Unload content
            CurrentGameState.UnloadContent();

            // Dispose current game state
            CurrentGameState.Dispose();
        }

        // Switch game state
        CurrentGameState = gameState;

        // Initialize
        CurrentGameState.Initialize();

        // LoadContent
        CurrentGameState.LoadContent();

        CurrentGameState.OnStateSwitched += CurrentGameState_OnStateSwitched;
    }
}
