using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Pong.entities;

public interface IEntity
{
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
    Rectangle GetBounds();
    void HandleCollision(IEntity otherEntity);
}