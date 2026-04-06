using Pong.entities;

namespace Pong.managers;

public static class CollisionManager
{
    private static bool IsColliding(IEntity e1, IEntity e2)
    {
        return e1.GetBounds().Intersects(e2.GetBounds());
    }

    public static void CheckAndHandleCollision(IEntity e1, IEntity e2)
    {
        var isColliding = IsColliding(e1, e2);

        if (!isColliding)
        {
            return;
        }
        
        e1.HandleCollision(e2);
        e2.HandleCollision(e1);
    }
}