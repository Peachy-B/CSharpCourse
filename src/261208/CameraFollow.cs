using ConsoleEngine;

// 12월 8일 — 똑같은 경로를 즉시 추적과 데드존으로 각각 관찰한다.
var map = new TileMap("....1....2....3....4....5....6....7....8");
foreach (int zone in new[] { 0, 4 })
{
    var camera = new Camera(10, 1) { DeadZoneWidth = zone };
    var screen = new Screen(camera.ViewWidth, camera.ViewHeight);
    Console.WriteLine(zone == 0 ? "즉시 추적" : "데드존 너비 4");

    foreach (int playerX in new[] { 5, 6, 7, 8, 7, 20, 35, 39 })
    {
        camera.Follow(playerX, 0);
        camera.ClampTo(map.Width, map.Height);
        screen.Clear();
        screen.SetView(camera);

        // 지형과 캐릭터에 같은 카메라를 적용한다.
        for (int x = 0; x < map.Width; x++)
            screen.DrawWorld(x, 0, map.GetTile(x, 0));
        screen.DrawWorld(playerX, 0, '@');

        Console.Write('|');
        for (int x = 0; x < screen.Width; x++) Console.Write(screen.GetChar(x, 0));
        Console.WriteLine($"| 월드 {playerX,2} - 카메라 {camera.X,2} = 화면 {camera.ToScreenX(playerX),2}");
    }
}

// 같은 카메라 이동량에 서로 다른 비율을 곱하면 먼 배경이 더 천천히 흐른다.
for (int cameraX = 0; cameraX <= 12; cameraX += 4)
    Console.WriteLine($"카메라 {cameraX,2} | 먼 산 {-cameraX * 0.25,3} | 가까운 나무 {-cameraX * 0.75,3}");
