using System.Drawing;

namespace TetrominoDodge;

public class GameEngine
{
    public int Width { get; }
    public int Height { get; }
    public float CellSize { get; } = 26f;

    public Player Player { get; private set; }
    public List<Tetromino> Blocks { get; } = new();
    public float SurvivalTime { get; private set; }
    public bool IsGameOver { get; private set; }

    private readonly Random _random = new();
    private float _spawnTimer;
    private float _spawnInterval = 0.65f;

    public GameEngine(int width, int height)
    {
        Width = width;
        Height = height;
        Player = new Player(width / 2f, height / 2f);
        Reset();
    }

    public void Reset()
    {
        Blocks.Clear();
        Player = new Player(Width / 2f, Height / 2f);
        SurvivalTime = 0f;
        IsGameOver = false;
        _spawnTimer = 0f;
        _spawnInterval = 0.65f;
    }

    public void Update(float deltaTime, bool up, bool down, bool left, bool right)
    {
        if (IsGameOver) return;

        SurvivalTime += deltaTime;

        float dx = (right ? 1 : 0) - (left ? 1 : 0);
        float dy = (down ? 1 : 0) - (up ? 1 : 0);
        Player.Move(dx, dy, deltaTime, Width, Height);

        // 시간이 지날수록 생성 간격 감소 (최소 0.18초)
        _spawnInterval = Math.Max(0.18f, 0.65f - SurvivalTime * 0.01f);
        _spawnTimer += deltaTime;

        if (_spawnTimer >= _spawnInterval)
        {
            _spawnTimer = 0f;
            SpawnTetromino();
        }

        for (int i = Blocks.Count - 1; i >= 0; i--)
        {
            var block = Blocks[i];
            block.Update(deltaTime);

            foreach (var rect in block.GetCellRects(CellSize))
            {
                if (Player.Intersects(rect))
                {
                    IsGameOver = true;
                    return;
                }
            }

            if (block.IsOutOfBounds(Width, Height, CellSize * 5))
            {
                Blocks.RemoveAt(i);
            }
        }
    }

    private void SpawnTetromino()
    {
        var types = Enum.GetValues<TetrominoType>();
        var type = types[_random.Next(types.Length)];
        int rotation = _random.Next(4);

        // 난이도 상승에 따른 속도 증가
        float baseSpeed = 160f + Math.Min(250f, SurvivalTime * 4f);
        float speed = baseSpeed + (float)(_random.NextDouble() * 80f);

        int direction = _random.Next(4); // 0: 위, 1: 아래, 2: 왼쪽, 3: 오른쪽
        float margin = CellSize * 2.5f;
        PointF pos;
        PointF vel;

        switch (direction)
        {
            case 0: // 위에서 아래로
                pos = new PointF(_random.Next(40, Width - 40), -margin);
                vel = new PointF((float)(_random.NextDouble() - 0.5) * 60f, speed);
                break;
            case 1: // 아래에서 위로
                pos = new PointF(_random.Next(40, Width - 40), Height + margin);
                vel = new PointF((float)(_random.NextDouble() - 0.5) * 60f, -speed);
                break;
            case 2: // 왼쪽에서 오른쪽으로
                pos = new PointF(-margin, _random.Next(40, Height - 40));
                vel = new PointF(speed, (float)(_random.NextDouble() - 0.5) * 60f);
                break;
            default: // 오른쪽에서 왼쪽으로
                pos = new PointF(Width + margin, _random.Next(40, Height - 40));
                vel = new PointF(-speed, (float)(_random.NextDouble() - 0.5) * 60f);
                break;
        }

        Blocks.Add(new Tetromino(type, pos, vel, rotation));
    }
}
