using ConsoleEngine;

// 게임 v1.1 — 차징 공격 기능 추가
class DodgeGame : GameBase
{
    private const int Width = 30;             // 규칙 1: 30×20칸
    private const int Height = 20;            //
    private const float SpawnInterval = 0.3f; // 규칙 3
    private const float RockSpeed = 10f;      //
    private const float GoalSeconds = 60f;    // 최종 목표

    // --- 차징 공격 관련 상수 ---
    private const float ChargeDuration = 1.0f;    // 완충까지 걸리는 시간(초)
    private const float ChargeGraceLimit = 0.35f; // 키 반복 입력 유예 시간 (콘솔 환경 보정)
    private const float LaserDisplayTime = 0.15f; // 레이저 이펙트 표시 시간(초)

    private readonly List<Rock> _rocks = new List<Rock>(); //
    private int _playerX = Width / 2;         // 맨 아래 줄 가운데
    private float _spawnTimer;                //
    private float _time;                      //
    private GameState _state = GameState.Playing; //

    private bool _wasd;                       // 조작: 화살표 ↔ A/D

    // --- 차징 공격 상태 변수 ---
    private float _chargeTime;                // 현재 차징된 시간
    private float _chargeGraceTimer;          // 마지막 스페이스바 입력 후 경과 시간
    private float _laserTimer;                // 레이저 화면 표시 남은 시간
    private int _laserX;                      // 레이저가 발사된 X 좌표

    public DodgeGame() : base(Width, Height) //
    {
        ShowStats = true; //
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));   // v0.4.0
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));  //
    }

    /// <summary>MoveCommand가 부른다. 진행 중일 때만, 화면 안에서만 움직인다.</summary>
    public void MovePlayer(int dx) //
    {
        if (_state != GameState.Playing) return; //
        int x = _playerX + dx; //
        if (x >= 0 && x < Width) _playerX = x;          // 규칙 2
    }

    protected override void Input(ConsoleKey key)    // 묶이지 않은 키만 온다
    {
        if (key == ConsoleKey.Escape) Quit();            // 규칙 6
        if (key == ConsoleKey.K) SwapControls(); //

        if (_state != GameState.Playing) //
        {
            if (key == ConsoleKey.R) Restart(); //
            return; //
        }
        if (key == ConsoleKey.LeftArrow && _playerX > 0) _playerX--; //
        if (key == ConsoleKey.RightArrow && _playerX < Width - 1) //
            _playerX++;                                   // 규칙 2
    }

    private void SwapControls() //
    {
        if (_wasd) //
        {
            Keys.Rebind(ConsoleKey.A, ConsoleKey.LeftArrow); //
            Keys.Rebind(ConsoleKey.D, ConsoleKey.RightArrow); //
        }
        else
        {
            Keys.Rebind(ConsoleKey.LeftArrow, ConsoleKey.A); //
            Keys.Rebind(ConsoleKey.RightArrow, ConsoleKey.D); //
        }
        _wasd = !_wasd; //
    }

    private void Restart() //
    {
        _rocks.Clear(); //
        _playerX = Width / 2; //
        _spawnTimer = 0f; //
        _time = 0f; //
        _chargeTime = 0f;
        _chargeGraceTimer = 0f;
        _laserTimer = 0f;
        _state = GameState.Playing; //
    }

    protected override void Update(float deltaTime) //
    {
        if (_state != GameState.Playing) //
        {
            if (Keyboard.WasPressed(ConsoleKey.R)) Restart();   // 이번 프레임에 R?
            return; //
        }

        _time += deltaTime; // 시간 경과 반영
        if (_time >= GoalSeconds) //
        {
            _state = GameState.Clear; //
            return; //
        }

        // 1. 차징 공격 로직 처리
        UpdateChargeAttack(deltaTime);

        // 2. 돌 생성 로직
        _spawnTimer -= deltaTime; //
        if (_spawnTimer <= 0f) //
        {
            _rocks.Add(new Rock(Random.Shared.Next(Width))); //
            _spawnTimer = SpawnInterval; //
        }

        // 3. 돌 이동 및 충돌 판정
        for (int i = _rocks.Count - 1; i >= 0; i--) //
        {
            Rock rock = _rocks[i]; //
            rock.Y += RockSpeed * deltaTime;             // 초당 10칸
            if ((int)rock.Y == Height - 1 && rock.X == _playerX) //
                _state = GameState.GameOver;              // 규칙 4
            if (rock.Y >= Height) _rocks.RemoveAt(i); //
        }
    }

    private void UpdateChargeAttack(float deltaTime)
    {
        // 레이저 이펙트 타이머 감소
        if (_laserTimer > 0f)
            _laserTimer -= deltaTime;

        // 스페이스바 입력 확인 (꾹 누르면 키 반복으로 계속 들어옴)
        if (Keyboard.WasPressed(ConsoleKey.Spacebar)) //
        {
            _chargeGraceTimer = 0f;
            _chargeTime += deltaTime;

            // 게이지가 100% 차면 발사!
            if (_chargeTime >= ChargeDuration)
            {
                FireLaser();
                _chargeTime = 0f;
            }
        }
        else if (_chargeTime > 0f)
        {
            // 키 반복 입력 사이의 짧은 공백은 유예 시간으로 버팀
            _chargeGraceTimer += deltaTime;
            if (_chargeGraceTimer <= ChargeGraceLimit)
            {
                _chargeTime += deltaTime;
                if (_chargeTime >= ChargeDuration)
                {
                    FireLaser();
                    _chargeTime = 0f;
                }
            }
            else
            {
                // 손을 떼면 게이지가 빠르게 감소
                _chargeTime = Math.Max(0f, _chargeTime - deltaTime * 2f);
            }
        }
    }

    private void FireLaser()
    {
        _laserX = _playerX;
        _laserTimer = LaserDisplayTime;

        // 현재 플레이어와 같은 X열에 있는 모든 돌 파괴
        for (int i = _rocks.Count - 1; i >= 0; i--)
        {
            if (_rocks[i].X == _laserX)
                _rocks.RemoveAt(i);
        }
    }

    protected override void Render(Screen screen) //
    {
        // 레이저 이펙트 그리기 (돌보다 먼저 그려서 자연스럽게 겹치도록)
        if (_laserTimer > 0f)
        {
            for (int y = 2; y < Height - 1; y++)
                screen.Draw(_laserX, y, '|');
        }

        foreach (Rock rock in _rocks) //
            screen.Draw(rock.X, (int)rock.Y, '*'); //

        // 차징 중일 때는 플레이어 모양을 'A'로 강조
        char playerChar = _chargeTime > 0f ? 'A' : '@'; //
        screen.Draw(_playerX, Height - 1, playerChar); //

        // 상단 UI 표시
        screen.DrawText(0, 0, $"TIME {(int)_time}/{(int)GoalSeconds}"); //
        screen.DrawText(0, 1, _wasd ? "MOVE A/D (K)" : "MOVE <-/-> (K)"); //

        // 차징 게이지 바 그리기 (예: CHG [■■■□□])
        int filled = (int)((_chargeTime / ChargeDuration) * 5);
        string gauge = new string('#', filled) + new string('-', 5 - filled);
        screen.DrawText(Width - 12, 1, $"CHG [{gauge}]");

        if (_state == GameState.GameOver) //
            screen.DrawText(5, 9, "GAME OVER - R: retry"); //
        if (_state == GameState.Clear) //
            screen.DrawText(6, 9, "CLEAR! - R: retry"); //
    }
}
