using FAudioCrash.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FAudioCrash;

public class Game1 : Engine
{
    public Game1()
        : base("Content", GraphicsProfile.HiDef)
    {
    }

    protected override void Initialize()
    {
        CurrentGameState = new FirstState(this);
        CurrentGameState.Initialize();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        base.LoadContent();
    }

    protected override void UnloadContent()
    {
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        base.Draw(gameTime);
    }
}
