using ConsoleEngine;

// 12월 4일 — 같은 칸에 높은 레이어부터 그려도 대사가 남는지 확인한다.
var screen = new Screen(9, 1);
var world = new World();
var pool = new Pool<GameObject>();

var first = Spawn(4);
world.Update(0);
DrawFrame("대사 표시", true);
DrawFrame("대사 제거", false);

first.Destroy();
world.Update(0); // 월드에서 제거될 때 ReturnToPool이 동작한다.
Console.WriteLine($"반납 후 대기 {pool.FreeCount}개, 누적 재사용 {pool.ReuseCount}회");

var second = Spawn(7);
world.Update(0);
DrawFrame("위치 변경", false);
Console.WriteLine($"같은 객체 {ReferenceEquals(first, second)}, 대기 {pool.FreeCount}개, 누적 재사용 {pool.ReuseCount}회");

GameObject Spawn(int x)
{
    GameObject? rock = pool.Get();
    if (rock == null)
    {
        rock = new GameObject("돌", x, 0);
        rock.AddComponent(new CharRenderer('O', ConsoleColor.Yellow, layer: 1));
        rock.AddComponent(new ReturnToPool(pool));
    }
    else
    {
        rock.Revive(x, 0); // 파괴 상태와 이전 좌표까지 초기화한다.
    }
    return world.Add(rock);
}

void DrawFrame(string label, bool showText)
{
    screen.Clear(); // 문자, 색, 레이어를 함께 지운다.
    if (showText) screen.DrawText(3, 0, "GO!", ConsoleColor.Cyan, layer: 2);
    world.Render(screen);
    screen.DrawText(0, 0, ".........", ConsoleColor.DarkGray, layer: 0);

    Console.Write($"{label} | ");
    for (int x = 0; x < screen.Width; x++)
    {
        Console.ForegroundColor = screen.GetColor(x, 0);
        Console.Write(screen.GetChar(x, 0));
    }
    Console.ResetColor();
    Console.WriteLine($" | 가운데 색 {screen.GetColor(4, 0)}");
}
