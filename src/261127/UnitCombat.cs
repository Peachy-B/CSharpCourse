// 11월 27일 — 필요한 능력만 인터페이스로 부여한다.
var scout = new Scout();
scout.Hide();
IDetector[] detectors = { new Radar(), new Patrol() };
foreach (IDetector detector in detectors)
    detector.Detect(scout);

var enemies = new Dictionary<int, Unit> { [7] = new Soldier(), [3] = scout };
Swing(7, 3, 7);
Swing(7);

void Swing(params int[] contacts)
{
    // 집합의 수명은 공격 한 번이다. 다음 공격에서는 같은 적을 다시 맞힐 수 있다.
    var hit = new HashSet<int>();
    Console.WriteLine("검 휘두르기");
    foreach (int id in contacts)
    {
        if (!hit.Add(id))
        {
            Console.WriteLine($"{id}번 중복 감지, 피해 생략");
            continue;
        }

        Unit target = enemies[id];
        target.TakeDamage(60);
        Console.WriteLine($"{id}번 남은 체력 {target.Hp}");
    }
}

// 자기 자신과 이미 비교한 쌍을 제외한다.
foreach (int count in new[] { 100, 200 })
{
    int pairs = 0;
    for (int i = 0; i < count; i++)
        for (int j = i + 1; j < count; j++)
            pairs++;

    Console.WriteLine($"체력 확인 {count}회, 충돌 후보 {pairs}쌍");
}

abstract class Unit
{
    public int Hp { get; private set; } = 100;

    public void TakeDamage(int damage)
    {
        if (damage > 0) Hp = Math.Max(0, Hp - damage);
    }
}

interface IHideable
{
    bool Hidden { get; }
    void Hide();
}

interface IDetector
{
    void Detect(IHideable target);
}

class Soldier : Unit { }

class Scout : Unit, IHideable
{
    public bool Hidden { get; private set; }
    public void Hide() => Hidden = true;
}

class Radar : IDetector
{
    public void Detect(IHideable target) =>
        Console.WriteLine(target.Hidden ? "레이더로 은신 감지" : "일반 신호");
}

class Patrol : Unit, IDetector
{
    public void Detect(IHideable target) =>
        Console.WriteLine(target.Hidden ? "육안으로는 보이지 않음" : "순찰 중 발견");
}
