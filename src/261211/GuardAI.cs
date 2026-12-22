// 12월 11일 — 발소리와 목격 정보를 구분하고, 시야에서 놓치면 마지막 위치로 간다.
var guard = new Guard();
guard.Tick();
guard.Tick(sound: 5);
guard.Tick(visiblePlayer: 6);
guard.Tick(visiblePlayer: 7);
guard.Tick(visiblePlayer: 8);
for (int tick = 0; tick < 5; tick++) guard.Tick(); // 시야에서 사라진 뒤 수색

// 같은 거리에서도 체력이 낮아지면 엄폐가 더 유리해진다.
foreach (int hp in new[] { 90, 20 })
{
    int distance = 4;
    int attack = Math.Max(0, 100 - distance * 10);
    int cover = 100 - hp;
    string choice = attack > cover ? "공격" : "엄폐";
    Console.WriteLine($"체력 {hp} | 공격 {attack}점, 엄폐 {cover}점 → {choice}");
}

// 공격 결정과 적중 판정 사이에 한 번 움직일 기회를 준다.
foreach (int move in new[] { 0, 1 })
{
    int playerX = 4;
    int attackX = playerX;
    Console.WriteLine($"! 다음 턴에 {attackX}번 칸 공격");
    playerX += move;
    Console.WriteLine($"플레이어 위치 {playerX} → {(playerX == attackX ? "피격" : "회피")}");
}

enum State { Patrol, Investigate, Chase }

class Guard
{
    State state = State.Patrol;
    int x;
    int target;
    int suspicion;
    const int Alert = 3;

    // 한 번 호출할 때마다 같은 시간이 흐른다. 보이지 않는 플레이어 위치는 전달받지 않는다.
    public void Tick(int? sound = null, int? visiblePlayer = null)
    {
        if (visiblePlayer.HasValue)
        {
            target = visiblePlayer.Value;
            suspicion = Math.Min(Alert, suspicion + 1);
            state = suspicion == Alert ? State.Chase : State.Investigate;
        }
        else
        {
            suspicion = Math.Max(0, suspicion - 1);
            if (sound.HasValue)
            {
                target = sound.Value;
                state = State.Investigate;
            }
            else if (state == State.Chase)
            {
                state = State.Investigate; // 마지막 목격 위치는 그대로 둔다.
            }
            else if (state == State.Investigate && x == target)
            {
                state = State.Patrol;
            }
        }

        if (state == State.Patrol && x == target)
            target = x == 0 ? 10 : 0;

        x += Math.Sign(target - x);
        string sign = state == State.Chase ? "!" : state == State.Investigate ? "?" : "-";
        Console.WriteLine($"{sign} {state,-11} 위치 {x} → 목표 {target} | 의심 {suspicion}/{Alert}");
    }
}
