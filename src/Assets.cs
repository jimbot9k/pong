using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Pong;

public static class Assets
{
    private static Texture2D _pixel;

    public static void Init(GraphicsDevice graphicsDevice)
    {
        _pixel = new Texture2D(graphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }
    
    public static Texture2D Pixel()
    {
        return _pixel;
    }
}