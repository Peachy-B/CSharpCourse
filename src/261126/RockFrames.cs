using ConsoleEngine;

// 11월 26일 — 돌이 옆 칸을 지나갈 때와 같은 칸에 닿을 때를 비교한다.
var screen = new Screen(16, 5);
const int playerX = 7;
int playerY = screen.Height - 1;
int score = 0;

foreach (int rockX in new[] { playerX + 1, playerX })
{
    // 0번 줄은 점수판이므로 돌은 1번 줄에서 출발한다.
    for (int rockY = 1; rockY <= playerY; rockY++)
    {
        bool hit = rockX == playerX && rockY == playerY;
        if (rockY == playerY && !hit) score++;

        screen.Clear();
        screen.DrawText(0, 0, $"SCORE {score}");
        screen.Draw(rockX, rockY, 'O');
        screen.Draw(playerX, playerY, hit ? 'X' : '@');
        if (hit) screen.DrawText(4, 2, "GAME OVER");

        PrintFrame(screen);
        if (hit) return;
    }
}

// 완성한 화면을 한 번에 출력한다. 복습할 때 비교하도록 이전 프레임도 남긴다.
static void PrintFrame(Screen screen)
{
    var frame = new System.Text.StringBuilder();
    for (int y = 0; y < screen.Height; y++)
    {
        frame.Append('|');
        for (int x = 0; x < screen.Width; x++)
            frame.Append(screen.GetChar(x, y));
        frame.AppendLine("|");
    }
    Console.WriteLine(frame);
}
