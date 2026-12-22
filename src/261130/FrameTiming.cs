using ConsoleEngine;

// 11월 30일 — 측정값은 그대로 기록하고, 게임에 전달할 시간만 제한한다.
var stats = new FrameStats(capacity: 3);
foreach (int ms in new[] { 10, 20, 30, 40 })
{
    stats.Add(ms / 1000f);
    Console.WriteLine($"{ms}ms 추가 | 최근 {stats.Count}개 평균 {stats.Average * 1000:F0}ms, 최대 {stats.Max * 1000:F0}ms");
}

Console.WriteLine($"긴 프레임 0.8초 → 갱신 {GameBase.ClampDeltaTime(0.8f):F2}초");

// 한 칸짜리 조각으로 낙하, 줄 완성, 대기열의 순서를 관찰한다.
char[,] board = { { '.', '.', '.' }, { '#', '.', '#' } };
var queue = new Queue<char>(new[] { 'A', 'B', 'C' });
char current = queue.Dequeue();
const int column = 1;
int row = 0;
const float interval = 0.5f;
float elapsed = 0.48f; // 직전 프레임까지 쌓인 시간

foreach (float seconds in new[] { 0.04f, 0.1f, 0.1f, 0.1f, 0.1f, 0.08f })
{
    elapsed += GameBase.ClampDeltaTime(seconds);
    while (elapsed >= interval)
    {
        elapsed -= interval; // 0으로 초기화하면 초과분이 사라진다.
        if (row + 1 < board.GetLength(0) && board[row + 1, column] == '.')
        {
            row++;
        }
        else
        {
            board[row, column] = current;
            if (IsFull(row))
            {
                Console.WriteLine("한 줄 완성!");
                ClearRow(row);
            }
            current = queue.Dequeue();
            row = 0;
        }
    }
    Console.WriteLine($"남은 시간 {elapsed:F2}초 | 현재 {current} 행 {row} | 다음 {queue.Peek()}");
}

bool IsFull(int y)
{
    for (int x = 0; x < board.GetLength(1); x++)
        if (board[y, x] == '.') return false;
    return true;
}

void ClearRow(int y)
{
    for (int x = 0; x < board.GetLength(1); x++)
    {
        for (int i = y; i > 0; i--)
            board[i, x] = board[i - 1, x];
        board[0, x] = '.';
    }
}
