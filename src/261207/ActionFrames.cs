using ConsoleEngine;

// 12월 7일 — 가로로 이어 붙인 동작을 3칸씩 잘라 한 장으로 쓴다.
var idle = new SpriteAnimation(new[] { new Sprite(" o ", "/|\\", "/ \\") }, 0.1f);
var walk = new SpriteAnimation(SpriteSheet.Cut(3,
    " o  o ",
    "/|\\-|-",
    "/   \\ "), 0.1f);
var attack = new SpriteAnimation(SpriteSheet.Cut(3,
    " o  o  o ",
    "\\| /|-/|>",
    "/ \\/ \\/ \\"), 0.1f, loop: false);

var world = new World();
var hero = world.Add(new GameObject("모험가"));
var animator = hero.AddComponent(new CharRenderer.Animator(idle));
var screen = new Screen(8, 3);
Motion motion = Motion.Idle;
bool wasDown = false;

world.Update(0); // 추가한 캐릭터를 월드에 등록한다.

// 한 글자는 0.05초다. 점은 대기, >는 이동, A는 공격이다.
foreach (char key in "..>>>>.AAAAAAA..")
{
    bool attackDown = key == 'A';
    bool justPressed = attackDown && !wasDown;
    wasDown = attackDown;

    if (motion == Motion.Attack && animator.IsFinished) Enter(Motion.Idle);
    if (motion != Motion.Attack)
    {
        if (motion == Motion.Idle && justPressed) Enter(Motion.Attack);
        else Enter(key == '>' ? Motion.Walk : Motion.Idle);
    }

    if (motion == Motion.Walk) hero.X += 1;
    screen.Clear();
    world.Render(screen);
    Console.WriteLine($"입력 {key} | {motion} | 그림 {animator.Animation.FrameIndexAt(animator.Time) + 1}");
    for (int y = 0; y < screen.Height; y++)
    {
        for (int x = 0; x < screen.Width; x++) Console.Write(screen.GetChar(x, y));
        Console.WriteLine();
    }
    world.Update(0.05f);
}

void Enter(Motion next)
{
    if (motion == next) return; // 매번 Play를 부르면 첫 그림에서 멈춘다.
    motion = next;
    animator.Play(next switch
    {
        Motion.Walk => walk,
        Motion.Attack => attack,
        _ => idle
    });
}

enum Motion { Idle, Walk, Attack }
