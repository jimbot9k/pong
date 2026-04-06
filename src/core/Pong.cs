using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Pong.entities;
using Pong.managers;

namespace Pong.core;

public class Pong : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private List<IEntity> _entities;
    private Ball _ball;
    private Paddle _paddle;
    private Paddle _aiPaddle;
    private readonly ScoreManager _scoreManager = new ScoreManager();
    private SpriteFont _scoreFont;

    public Pong()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        Assets.Init(GraphicsDevice);

        _ball = new Ball(new Vector2(400, 240), _scoreManager);
        _paddle = new Paddle(10, 190, Keys.W, Keys.S);
        _aiPaddle = new Paddle(770, 190, Keys.Up, Keys.Down);
        
        _entities = [_ball, _paddle, _aiPaddle];
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _scoreFont = Content.Load<SpriteFont>("ScoreFont");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        foreach (var entity in _entities)
        {
            entity.Update(gameTime);
        }

        HandleCollisions();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();
        foreach (var entity in _entities)
        {
            entity.Draw(_spriteBatch);
        }
        _spriteBatch.DrawString(_scoreFont, $"Player: {_scoreManager.GetPlayerScore()} | AI: {_scoreManager.GetAiScore()}", new Vector2(100, 20), Color.White);
        _spriteBatch.End();
        
        base.Draw(gameTime);
    }
    
    private void HandleCollisions()
    {
        CollisionManager.CheckAndHandleCollision(_ball, _paddle);
        CollisionManager.CheckAndHandleCollision(_ball, _aiPaddle);
    }
}
