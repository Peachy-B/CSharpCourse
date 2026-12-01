using ConsoleEngine;

namespace Platformer;

public class PlatformerGame : GameBase
{
    private const int Width = 48;
    private const int Height = 25;
    private const float Gravity = 38f;
    private const float JumpForce = -16.5f;
    private const float MoveStep = 1.0f;

    private readonly Player _player = new Player();
    private LevelData _level;
    private GameState _state = GameState.Playing;
    private int _score;
    private float _elapsedTime;

    public PlatformerGame() : base(Width, Height, framesPerSecond: 30)
    {
        ShowStats = true;
        _level = LevelData.CreateStage1(Width, Height);
        ResetGame();

        Keys.Bind(ConsoleKey.LeftArrow, new MoveHorizontalCommand(this, -1));
        Keys.Bind(ConsoleKey.RightArrow, new MoveHorizontalCommand(this, +1));
        Keys.Bind(ConsoleKey.A, new MoveHorizontalCommand(this, -1));
        Keys.Bind(ConsoleKey.D, new MoveHorizontalCommand(this, +1));
        Keys.Bind(ConsoleKey.Spacebar, new JumpCommand(this));
        Keys.Bind(ConsoleKey.UpArrow, new JumpCommand(this));
        Keys.Bind(ConsoleKey.W, new JumpCommand(this));
    }

    public void MoveHorizontal(int direction)
    {
        if (_state != GameState.Playing) return;

        float nextX = _player.X + direction * MoveStep;
        if (nextX >= 0 && nextX < Width)
        {
            _player.X = nextX;
        }
    }

    public void Jump()
    {
        if (_state != GameState.Playing) return;

        if (_player.IsGrounded)
        {
            _player.VelocityY = JumpForce;
            _player.IsGrounded = false;
        }
    }

    protected override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape)
        {
            Quit();
            return;
        }

        if (_state != GameState.Playing && key == ConsoleKey.R)
        {
            ResetGame();
        }
    }

    private void ResetGame()
    {
        _level = LevelData.CreateStage1(Width, Height);
        _player.Reset(_level.PlayerStartX, _level.PlayerStartY);
        _score = 0;
        _elapsedTime = 0f;
        _state = GameState.Playing;
    }

    protected override void Update(float deltaTime)
    {
        if (_state != GameState.Playing)
        {
            if (Keyboard.WasPressed(ConsoleKey.R))
            {
                ResetGame();
            }
            return;
        }

        _elapsedTime += deltaTime;

        // 1. 움직이는 발판 갱신 및 탑승 처리
        foreach (Platform platform in _level.Platforms)
        {
            float deltaX = platform.Update(deltaTime);
            if (platform.IsMoving && _player.IsGrounded && IsStandingOn(_player.GridX, _player.GridY, platform))
            {
                _player.X = Math.Clamp(_player.X + deltaX, 0f, Width - 1f);
            }
        }

        // 2. 중력 및 수직 이동 적용
        float prevY = _player.Y;
        _player.VelocityY += Gravity * deltaTime;
        _player.Y += _player.VelocityY * deltaTime;
        _player.IsGrounded = false;

        // 3. 발판 착지 판정 (위에서 아래로 떨어질 때)
        if (_player.VelocityY >= 0f)
        {
            int px = _player.GridX;
            int prevBottom = (int)MathF.Floor(prevY);
            int currBottom = (int)MathF.Floor(_player.Y);

            foreach (Platform platform in _level.Platforms)
            {
                if (px >= platform.CurrentX && px < platform.CurrentX + platform.Width)
                {
                    if (prevBottom < platform.Y && currBottom >= platform.Y - 1)
                    {
                        _player.Y = platform.Y - 1;
                        _player.VelocityY = 0f;
                        _player.IsGrounded = true;
                        break;
                    }
                }
            }
        }

        // 화면 아래로 추락 시 게임 오버
        if (_player.Y >= Height)
        {
            _state = GameState.GameOver;
            return;
        }

        int playerX = _player.GridX;
        int playerY = _player.GridY;

        // 4. 코인 획득 판정
        foreach (Coin coin in _level.Coins)
        {
            if (!coin.IsCollected && coin.X == playerX && coin.Y == playerY)
            {
                coin.IsCollected = true;
                _score += 100;
            }
        }

        // 5. 가시(함정) 충돌 판정
        foreach (Spike spike in _level.Spikes)
        {
            if (spike.X == playerX && spike.Y == playerY)
            {
                _state = GameState.GameOver;
                return;
            }
        }

        // 6. 목표 지점 도달 판정
        if (_level.Goal.X == playerX && _level.Goal.Y == playerY)
        {
            _state = GameState.Clear;
        }
    }

    private static bool IsStandingOn(int playerX, int playerY, Platform platform)
    {
        return playerY == platform.Y - 1 &&
               playerX >= platform.CurrentX &&
               playerX < platform.CurrentX + platform.Width;
    }

    protected override void Render(Screen screen)
    {
        // 발판 그리기
        foreach (Platform platform in _level.Platforms)
        {
            char tile = platform.IsMoving ? '=' : '#';
            int startX = platform.CurrentX;
            for (int i = 0; i < platform.Width; i++)
            {
                int drawX = startX + i;
                if (drawX >= 0 && drawX < Width && platform.Y >= 0 && platform.Y < Height)
                {
                    screen.Draw(drawX, platform.Y, tile);
                }
            }
        }

        // 코인 그리기
        foreach (Coin coin in _level.Coins)
        {
            if (!coin.IsCollected)
            {
                screen.Draw(coin.X, coin.Y, 'o');
            }
        }

        // 가시 그리기
        foreach (Spike spike in _level.Spikes)
        {
            screen.Draw(spike.X, spike.Y, '^');
        }

        // 목표 지점 그리기
        screen.Draw(_level.Goal.X, _level.Goal.Y, 'F');

        // 플레이어 그리기
        if (_player.GridY >= 0 && _player.GridY < Height)
        {
            screen.Draw(_player.GridX, _player.GridY, '@');
        }

        // 상단 HUD
        screen.DrawText(0, 0, $"SCORE: {_score}  TIME: {_elapsedTime:0.0}s");
        screen.DrawText(0, 1, "MOVE: A/D or <-/-> | JUMP: SPACE/W/UP");

        if (_state == GameState.GameOver)
        {
            screen.DrawText(Width / 2 - 11, Height / 2, "GAME OVER - Press R");
        }
        else if (_state == GameState.Clear)
        {
            screen.DrawText(Width / 2 - 12, Height / 2, "STAGE CLEAR! - Press R");
        }
    }
}
