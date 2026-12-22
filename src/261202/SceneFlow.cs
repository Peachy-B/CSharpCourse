using ConsoleEngine;

// 12월 2일 — 메뉴를 닫으면 직전 장면으로 돌아가고, 전투 결과는 세션에 남는다.
var session = new Session();
var scenes = new SceneManager();
scenes.Push(new Title(session));

Step(ConsoleKey.Enter);       // 타이틀을 필드로 교체
Step(ConsoleKey.RightArrow, 1);
Step(ConsoleKey.P);
Step(ConsoleKey.S, 2);        // 일시 정지 위에 설정 열기
Step(ConsoleKey.Escape, 3);
Step(ConsoleKey.Escape);
Step(ConsoleKey.B);
Step(ConsoleKey.Enter);       // 전투 피해 반영
Step(ConsoleKey.B);           // 다음 전투의 시작 체력 확인

void Step(ConsoleKey key, float seconds = 0)
{
    scenes.HandleKey(key);
    scenes.Update(seconds); // 엔진은 갱신이 끝날 때 전환 요청을 처리한다.
    Console.WriteLine($"{key,-10} → {scenes.Current?.GetType().Name,-9} 깊이 {scenes.Count} | " +
                      $"위치 {session.X}  체력 {session.Hp}  폭탄 {session.BombSeconds}초");
}

class Session
{
    public int X;
    public int Hp = 100;
    public float BombSeconds = 10;
}

// 콘솔을 지우지 않아야 이전 단계의 기록과 비교할 수 있다.
abstract class LogScene : Scene
{
    public override void Exit() { }
}

class Title(Session session) : LogScene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Enter) ChangeTo(new Field(session));
    }
}

class Field(Session session) : LogScene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.RightArrow) session.X++;
        if (key == ConsoleKey.P) PushScene(new Pause());
        if (key == ConsoleKey.B) ChangeTo(new Battle(session));
    }

    public override void Update(float deltaTime)
    {
        session.BombSeconds = Math.Max(0, session.BombSeconds - deltaTime);
    }
}

class Pause : LogScene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.S) PushScene(new Settings());
        if (key == ConsoleKey.Escape) PopScene();
    }
}

class Settings : LogScene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) PopScene();
    }
}

class Battle(Session session) : LogScene
{
    public override void Input(ConsoleKey key)
    {
        if (key != ConsoleKey.Enter) return;
        session.Hp = Math.Max(0, session.Hp - 25);
        ChangeTo(new Field(session));
    }
}
