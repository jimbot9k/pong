using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Pong.entities;

public class Paddle(int x, int y, Keys up, Keys down) : IEntity
{
    private Rectangle _bounds = new(x, y, 20, 100);
    private const float Speed = 500f;

    public void Update(GameTime gt)
    {
        var dt = (float)gt.ElapsedGameTime.TotalSeconds;

        var kState = Keyboard.GetState();
        if (kState.IsKeyDown(up)) _bounds.Y -= (int)(Speed * dt);
        if (kState.IsKeyDown(down)) _bounds.Y += (int)(Speed * dt);
        _bounds.Y = Math.Clamp(_bounds.Y, 0, 480 - _bounds.Height);
    }
    
    public void Draw(SpriteBatch spriteBatch) => spriteBatch.Draw(Assets.Pixel(), _bounds, Color.Red);
    
    public Rectangle GetBounds() => _bounds;

    public void HandleCollision(IEntity otherEntity)
    {}
}