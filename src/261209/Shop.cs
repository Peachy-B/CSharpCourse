using System.Text.Json;

// 12월 9일 — shop.json에서 시작 자금만 800에서 1300으로 바꾸고 다시 실행해 보자.
// 빌드할 때 JSON도 실행 파일 옆에 복사되므로 실행한 폴더에 의존하지 않는다.
string path = Path.Combine(AppContext.BaseDirectory, "shop.json");
var data = JsonSerializer.Deserialize<GameData>(File.ReadAllText(path), JsonSerializerOptions.Web)
    ?? throw new InvalidDataException("상점 데이터를 읽을 수 없습니다.");

int cash = data.StartingCash;
Console.WriteLine($"시작 체력 {data.PlayerHp}, 자금 {cash}");
foreach (Weapon item in data.Weapons)
{
    string state = cash >= item.Price ? "구매 가능" : "자금 부족";
    Console.WriteLine($"{item.Name} {item.Price}원 | {state}");
}

// 이번 실습에서는 구매 가능한 무기 중 가장 비싼 것을 한 번 장착한다.
Weapon equipped = data.Weapons.Where(item => item.Price <= cash).MaxBy(item => item.Price)
    ?? throw new InvalidDataException("구매할 수 있는 무기가 없습니다.");
cash -= equipped.Price;
Console.WriteLine($"{equipped.Name} 장착, 잔액 {cash}원");

// 첫 발은 즉시 발사한다. 적을 바꿀 때도 같은 발사 간격을 적용한다.
// 재장전이나 빗나감이 없다고 가정하고 스테이지별 소요 시간을 비교한다.
for (int i = 0; i < data.Stages.Length; i++)
{
    Stage stage = data.Stages[i];
    if (equipped.Damage <= 0 || equipped.FireIntervalMs <= 0 || stage.EnemyCount <= 0 || stage.EnemyHp <= 0)
        throw new InvalidDataException("피해량, 발사 간격, 적 수와 체력은 양수여야 합니다.");

    int shotsPerEnemy = (int)Math.Ceiling((double)stage.EnemyHp / equipped.Damage);
    int shots = shotsPerEnemy * stage.EnemyCount;
    double seconds = (shots - 1) * equipped.FireIntervalMs / 1000.0;
    cash += stage.Reward;
    Console.WriteLine($"{i + 1}단계 | 적 {stage.EnemyCount}명, {shots}발, {seconds:F2}초, 보상 후 {cash}원");
}

record GameData(int StartingCash, int PlayerHp, Weapon[] Weapons, Stage[] Stages);
record Weapon(string Name, int Price, int Damage, int FireIntervalMs);
record Stage(int EnemyHp, int EnemyCount, int Reward);
