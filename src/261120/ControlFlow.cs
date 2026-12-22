// 11월 20일 — 조건문, 반복문, 무기 강화 순서로 실습한다.
// --play를 넣으면 가위바위보와 무기 강화를 직접 조작할 수 있다.
bool play = args.Contains("--play");
int wallet = 1000;
int cost = 500;
if (wallet >= cost)
    Console.WriteLine("강화를 합니다.");
else
    Console.WriteLine("돈이 부족합니다.");

Console.WriteLine("가위바위보 [1] 주먹 [2] 가위 [3] 보");
string? input = play ? Console.ReadLine() : "2";
Choice other = play ? (Choice)Random.Shared.Next(1, 4) : Choice.Paper;
Console.WriteLine($"상대 선택 {(int)other}");

if (!int.TryParse(input, out int choice))
    Console.WriteLine("숫자를 입력하세요.");
else if (choice == (int)Choice.Rock)
    Console.WriteLine("주먹을 냈습니다.");
else if (choice == (int)Choice.Scissors)
    Console.WriteLine("가위를 냈습니다.");
else if (choice == (int)Choice.Paper)
    Console.WriteLine("보를 냈습니다.");
else
    Console.WriteLine("잘못된 입력을 받았습니다.");

Loops.Run();

// 자동 실습은 난수 시드를 고정해 일지의 강화 두 번 → 판매 → 종료를 재현한다.
if (play)
    UpgradeLoop.Run(Console.In, Random.Shared);
else
    UpgradeLoop.Run(new StringReader("1\n1\n2\n0"), new Random(0));

