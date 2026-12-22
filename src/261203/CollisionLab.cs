using ConsoleEngine;

// 12월 3일 — 같은 판정 상자를 쓰되 움직임은 플레이어에만 붙인다.
var world = new World();
var player = world.Add(new GameObject("플레이어", 1, 0));
player.AddComponent(new BoxCollider());
player.AddComponent(new CharRenderer.Mover(10, 0));
player.AddComponent(new CharRenderer('@'));
var contacts = player.AddComponent(new ContactCounter());

var wall = world.Add(new GameObject("벽", 4, 0));
wall.AddComponent(new BoxCollider { IsSolid = true });
wall.AddComponent(new CharRenderer('#'));

var screen = new Screen(8, 1);
for (int step = 1; step <= 3; step++)
{
    float nextX = player.X + 1;
    world.Update(0.1f);
    screen.Clear();
    world.Render(screen);
    for (int x = 0; x < screen.Width; x++) Console.Write(screen.GetChar(x, 0));
    Console.WriteLine($" | 시도 X {nextX} → 실제 X {player.X}, 누적 충돌 {contacts.Count}회");
}

// 변만 맞닿은 상자는 겹치지 않는다. 몸을 낮추면 높은 공격도 피할 수 있다.
var attack = new Box(2, 0, 3, 1);
Console.WriteLine($"서 있을 때 피격 {attack.Overlaps(new Box(4, 0, 1, 2))}");
Console.WriteLine($"웅크릴 때 피격 {attack.Overlaps(new Box(4, 1, 1, 1))}");

// 수평으로만 움직이는 탄환은 출발점부터 도착점까지 덮는 상자도 검사한다.
var start = new Box(1, 0, 1, 1);
var end = new Box(6, 0, 1, 1);
var path = new Box(start.X, start.Y, end.Right - start.X, start.Height);
var barrier = wall.GetComponent<BoxCollider>()!.Bounds;
Console.WriteLine($"탄환과 벽 | 출발 {start.Overlaps(barrier)}, 도착 {end.Overlaps(barrier)}, 경로 {path.Overlaps(barrier)}");

class ContactCounter : Component, ICollisionListener
{
    public int Count { get; private set; }
    public void OnCollision(GameObject other) => Count++;
}
