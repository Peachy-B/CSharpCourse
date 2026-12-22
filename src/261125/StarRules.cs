// 11월 25일 — 팀원이 같은 입력으로 별 획득 전후를 검토한다.
// 금색 별은 한 번만 1점, 회색 별은 즉시 종료한다.
var stars = new Dictionary<int, Star> { [2] = Star.Gold, [5] = Star.Gray };
int score = 0;
bool gameOver = false;

Console.WriteLine("@ 플레이어   * 금색 별   # 회색 별   X 충돌");
foreach (int playerX in new[] { 1, 2, 2, 3, 4, 5 })
{
    CheckContact(playerX);
    Draw(playerX);
    if (gameOver) break;
}

void CheckContact(int x)
{
    if (!stars.TryGetValue(x, out Star star)) return;

    if (star == Star.Gold)
    {
        stars.Remove(x); // 다음 프레임에도 같은 칸에 머무르면?
        score++;
    }
    else
    {
        gameOver = true;
    }
}

void Draw(int playerX)
{
    char[] row = ".......".ToCharArray();
    foreach (var (x, star) in stars)
        row[x] = star == Star.Gold ? '*' : '#';

    row[playerX] = gameOver ? 'X' : '@';
    string result = gameOver ? "종료" : "진행";
    Console.WriteLine($"{new string(row)}  위치 {playerX}  점수 {score}  남은 별 {stars.Count}  {result}");
}

enum Star { Gold, Gray }
