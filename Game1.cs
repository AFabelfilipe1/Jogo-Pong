using System.ComponentModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PongGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // Texturas para desenhar retangulos
    private Texture2D _pixelTexture;

    // Dimensoes da tela
    private int _screenWidth = 800;
    private int _screenHeight = 600;

    // Raquete do jogador
    private Rectangle _player;
    private int _playerSpeed = 8;

    // Raquete do oponente
    private Rectangle _cpu;
    private int _cpuSpeed = 6;

    // Bola
    private Rectangle _ball;
    private int _ballSpeedX = 5;
    private int _ballSpeedY = 5;

    // Placar
    private int _playerScore = 0;
    private int _cpuScore = 0;

    // Rectangle è struct que representa um retangulo, ele vai guardar a posicao e o tamanho dos objetos do jogo

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        // Configura a resolucao da tela
        _graphics.PreferredBackBufferWidth = _screenWidth;
        _graphics.PreferredBackBufferHeight = _screenHeight;
        _graphics.ApplyChanges();

        // Titulo da janela
        Window.Title = "Jogo do Pong - Abel Filipe";

        // Inicializa a raquete do jogador
        _player = new Rectangle(
            30, // posicao X
            (_screenHeight / 2) - 50, // posicao Y
            15, // largura
            100 // altura
        );

        // Inicializa a raquete do oponente
        _cpu = new Rectangle(
            _screenWidth - 45, // posicao X
            (_screenHeight / 2) - 50, // posicao Y
            15, // largura
            100 // altura
        );

        // Inicializa a bola
        _ball = new Rectangle(
            (_screenWidth / 2) - 10, // posicao X 
            (_screenHeight / 2) - 10, // posicao Y
            20, // largura
            20 // altura
        );

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
        _pixelTexture.SetData(new[] { Color.White });

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        // CPU segue a bola - IA do oponente simples
        int cpuCenter = _cpu.Y + (_cpu.Height / 2);
        int ballCenter = _ball.Y + ( _ball.Height / 2);

        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // input do jogador
        var keyboardState = Keyboard.GetState();

        // Movimenta a raquete do jogador
        if (keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up))
        {
            _player.Y -= _playerSpeed;
        }

        if (keyboardState.IsKeyDown(Keys.S) || keyboardState.IsKeyDown(Keys.Down))
        {
            _player.Y += _playerSpeed;
        }

        // Mantem a raquete do jogador dentro da tela
        if (_player.Y < 0)
            _player.Y = 0;
        if (_player.Y > _screenHeight - _player.Height)
            _player.Y = _screenHeight - _player.Height;

        if (cpuCenter < ballCenter - 10)
        {
            _cpu.Y += _cpuSpeed;
        }
        else if (cpuCenter > ballCenter + 10)
        {
            _cpu.Y -= _cpuSpeed;
        }

        // limitar a raquete do cpu dentro da tela
        if (_cpu.Y < 0)
            _cpu.Y = 0;
        if (_cpu.Y > _screenHeight - _cpu.Height)
            _cpu.Y = _screenHeight - _cpu.Height;
            
        // TODO: Add your update logic here

        _ball.X += _ballSpeedX;
        _ball.Y += _ballSpeedY;

        // colisao com a parte superior e inferior da tela 
        if (_ball.Intersects(_player) || _ball.Intersects(_cpu))
        {
            _ballSpeedX *= -1;
        }

        // colisao com as raquetes
        // intersects verifica se dois retangulos estao se tocando
        // ele é metodo do Rectangle que retorna true ou false
        if (_ball.Intersects(_player) || _ball.Intersects(_cpu))
        {
            _ballSpeedX *= -1;
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin();

        _spriteBatch.Draw(_pixelTexture, _player, Color.White);
        _spriteBatch.Draw(_pixelTexture, _cpu, Color.White);
        _spriteBatch.Draw(_pixelTexture, _ball, Color.White);

        // TODO: Add your drawing code here
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
