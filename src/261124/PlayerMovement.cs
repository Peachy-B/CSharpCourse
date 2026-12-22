// 11월 24일 — 같은 1초를 30번과 60번으로 나누어 이동해 보자.
foreach (int fps in new[] { 30, 60 })
{
    var player = new Player(44, 18);
    int start = player.GridX;
    for (int frame = 0; frame < fps; frame++)
    {
        // 매 프레임 오른쪽 키를 누른 것으로 가정한다.
        player.Move(1, 0, 1.0 / fps);
        if (frame < 3)
            Console.WriteLine($"{fps} FPS | 실제 X {player.X:F1} → 화면 X {player.GridX}");
    }
    Console.WriteLine($"{fps} FPS | 1초 뒤 {start} → {player.GridX} ({player.GridX - start}칸 이동)");
}

var saved = new Player(44, 18, 42, 7);
Console.WriteLine($"이어하기 ({saved.GridX}, {saved.GridY})");
saved.Move(1, 0, 0.5);
Console.WriteLine($"오른쪽 경계에서 정지 ({saved.GridX}, {saved.GridY})");

class Player
{
    const double Speed = 18;
    readonly int width;
    readonly int height;
    public double X { get; private set; }
    public double Y { get; private set; }
    public int GridX => (int)Math.Round(X);
    public int GridY => (int)Math.Round(Y);

    // 새 게임도 이어하기와 같은 초기화 과정을 거친다.
    public Player(int width, int height) : this(width, height, width / 2, height / 2) { }

    public Player(int width, int height, double x, double y)
    {
        this.width = width;
        this.height = height;
        X = Math.Clamp(x, 0, width - 1);
        Y = Math.Clamp(y, 0, height - 1);
    }

    public void Move(int dx, int dy, double deltaTime)
    {
        // 가로보다 긴 콘솔 칸의 높이를 고려해 세로 속도를 조정한다.
        X = Math.Clamp(X + dx * Speed * deltaTime, 0, width - 1);
        Y = Math.Clamp(Y + dy * Speed * 0.6 * deltaTime, 0, height - 1);
    }
}
