using System.Numerics;

// 12월 10일 — 오른쪽이 +X, 위쪽이 +Y인 평면을 사용한다.
foreach (Vector2 input in new[] { Vector2.Zero, Vector2.UnitX, new Vector2(1, 1) })
{
    // 길이가 0인 벡터에는 방향이 없다.
    Vector2 direction = input == Vector2.Zero ? Vector2.Zero : Vector2.Normalize(input);
    foreach (int fps in new[] { 30, 60 })
    {
        Vector2 position = Vector2.Zero;
        float deltaTime = 1f / fps;
        for (int frame = 0; frame < fps; frame++)
            position += direction * 6f * deltaTime;

        Console.WriteLine($"입력 {input} | {fps} FPS | 1초 이동 거리 {position.Length():F2}");
    }
}

// 내적은 시야 안인지, 외적의 부호는 어느 쪽으로 회전할지 알려 준다.
Vector2 car = new(2, 2);
Vector2 forward = Vector2.UnitX;
float threshold = MathF.Cos(45 * MathF.PI / 180);
foreach (Vector2 goal in new Vector2[] { new(5, 2), new(5, 4), new(5, 0), new(1, 3) })
{
    if (goal == car) continue;
    Vector2 toGoal = Vector2.Normalize(goal - car);
    float dot = Vector2.Dot(forward, toGoal);
    float cross = forward.X * toGoal.Y - forward.Y * toGoal.X;
    string side = cross > 0 ? "왼쪽" : cross < 0 ? "오른쪽" : dot > 0 ? "정면" : "후방";
    Console.WriteLine($"목표 {goal} | 내적 {dot:F2}, 외적 {cross:F2} | {side}, 시야 안 {dot >= threshold}");
}

// 두 선분에서 각각 구한 중간점을 다시 보간하면 2차 베지어 곡선이 된다.
Vector2 start = new(0, 0);
Vector2 control = new(4, 8);
Vector2 end = new(8, 0);
for (int i = 0; i <= 4; i++)
{
    float t = i / 4f;
    Vector2 a = Vector2.Lerp(start, control, t);
    Vector2 b = Vector2.Lerp(control, end, t);
    Console.WriteLine($"진행률 {t:P0} | 직선 {Vector2.Lerp(start, end, t)} | 곡선 {Vector2.Lerp(a, b, t)}");
}
