using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Pong.managers;

namespace Pong.entities;

public class Ball(Vector2 startPosition, ScoreManager scoreManager) : IEntity
{
    private Vector2 _position = startPosition;
    private Vector2 _velocity = new Vector2(200f, 200f);
    private const int Size = 15;

    private void HandlePaddleCollision()
    {
        _velocity.X *= -1;
        _position.X += (_velocity.X > 0) ? 5 : -5;
    }

    public void Update (GameTime gt)
    {
        var dt = (float)gt.ElapsedGameTime.TotalSeconds;
        _position += _velocity * dt;
        if (_position.Y is <= 0 or >= 480 - Size)
        {
            _velocity.Y *= -1;
        }
        
        
        switch (_position.X)
        {
            case <= 0:
                scoreManager.IncrementAiScore();
                _position =  startPosition;
                _velocity.X *= -1;
                break;
            case >= 800 - Size:
                scoreManager.IncrementPlayerScore();
                _position =  startPosition;
                _velocity.X *= -1;
                break;
        }
    }
    
    public Rectangle GetBounds() => new ((int)_position.X, (int)_position.Y, Size, Size);
    public void Draw(SpriteBatch spriteBatch) => spriteBatch.Draw(Assets.Pixel(), GetBounds(), Color.White);

    public void HandleCollision(IEntity otherEntity)
    {
        if (otherEntity is Paddle paddle)
        {
            HandlePaddleCollision();
        }
    }
}