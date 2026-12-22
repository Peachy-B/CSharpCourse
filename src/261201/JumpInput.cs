using ConsoleEngine;

// 12월 1일 — 프레임 수 대신 발판을 떠난 뒤의 실제 시간(ms)을 비교한다.
foreach (int delay in new[] { 80, 120 })
{
    var jump = new JumpController();
    jump.Update(0, grounded: true);
    jump.Update(delay, grounded: false, key: ConsoleKey.Spacebar);
    jump.Update(delay + 10, grounded: false, key: ConsoleKey.Spacebar);
    Console.WriteLine($"발판 이탈 {delay}ms 뒤 입력 후 재입력 → 점프 {jump.Count}회");
}

foreach (int wait in new[] { 80, 120 })
{
    var jump = new JumpController();
    jump.Update(0, grounded: false, key: ConsoleKey.J);
    jump.Update(wait, grounded: true);
    jump.Update(wait + 10, grounded: false);
    jump.Update(wait + 20, grounded: true); // 80ms에 쓴 입력이 남았다면 여기서 또 뛴다.
    Console.WriteLine($"입력 {wait}ms 뒤 착지, 20ms 뒤 재착지 → 점프 {jump.Count}회");
}

class JumpController
{
    const int CoyoteMs = 100;
    const int BufferMs = 100;
    int? lastGroundMs;
    int? pressedMs;
    int frameMs;
    readonly KeyMap keys = new();
    public int Count { get; private set; }

    public JumpController()
    {
        // 두 키는 같은 명령을 실행한다. 실제 점프 가능 여부는 갱신 단계에서 판단한다.
        var request = new JumpCommand(() => pressedMs = frameMs);
        keys.Bind(ConsoleKey.Spacebar, request);
        keys.Bind(ConsoleKey.J, request);
    }

    public void Update(int nowMs, bool grounded, ConsoleKey? key = null)
    {
        frameMs = nowMs;
        if (grounded) lastGroundMs = nowMs;
        if (key.HasValue) keys.Handle(key.Value);

        if (nowMs - lastGroundMs > CoyoteMs) lastGroundMs = null;
        if (nowMs - pressedMs > BufferMs) pressedMs = null;

        // 접지 기회와 입력을 둘 다 소모해야 공중 재점프와 자동 점프를 막는다.
        if (lastGroundMs.HasValue && pressedMs.HasValue)
        {
            Count++;
            lastGroundMs = null;
            pressedMs = null;
        }
    }
}

class JumpCommand(Action request) : ICommand
{
    public void Execute() => request();
}
