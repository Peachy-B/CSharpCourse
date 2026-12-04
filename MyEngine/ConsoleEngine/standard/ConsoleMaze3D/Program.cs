using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace ConsoleMaze3D
{
    // 1. 입력 상태 열거형 (3가지 상태)
    public enum InputState
    {
        None,
        Pressed,  // 눌렀을 때 (1프레임)
        Held,     // 누르는 중
        Released  // 뗐을 때 (1프레임)
    }

    // 2. 장면(Scene) 열거형
    public enum SceneType
    {
        Title,
        Game,
        Result
    }

    // Windows API를 이용한 실시간 키 입력 관리자
    public static class InputManager
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private static readonly Dictionary<ConsoleKey, bool> _prevKeys = new();
        private static readonly Dictionary<ConsoleKey, InputState> _keyStates = new();

        private static readonly ConsoleKey[] _trackedKeys =
        {
            ConsoleKey.W, ConsoleKey.A, ConsoleKey.S, ConsoleKey.D,
            ConsoleKey.UpArrow, ConsoleKey.DownArrow, ConsoleKey.LeftArrow, ConsoleKey.RightArrow,
            ConsoleKey.Enter, ConsoleKey.Spacebar, ConsoleKey.Escape
        };

        static InputManager()
        {
            foreach (var key in _trackedKeys)
            {
                _prevKeys[key] = false;
                _keyStates[key] = InputState.None;
            }
        }

        public static void Update()
        {
            foreach (var key in _trackedKeys)
            {
                bool isDown = (GetAsyncKeyState((int)key) & 0x8000) != 0;
                bool wasDown = _prevKeys[key];

                if (isDown && !wasDown)
                    _keyStates[key] = InputState.Pressed;
                else if (isDown && wasDown)
                    _keyStates[key] = InputState.Held;
                else if (!isDown && wasDown)
                    _keyStates[key] = InputState.Released;
                else
                    _keyStates[key] = InputState.None;

                _prevKeys[key] = isDown;
            }
        }

        public static InputState GetKeyState(ConsoleKey key)
        {
            return _keyStates.TryGetValue(key, out var state) ? state : InputState.None;
        }
    }

    // RGB 픽셀 구조체
    public struct ColorRGB
    {
        public byte R, G, B;
        public ColorRGB(byte r, byte g, byte b) { R = r; G = g; B = b; }

        // 깊이(거리)에 따른 명암 조절 함수
        public ColorRGB ApplyDepth(double factor)
        {
            factor = Math.Clamp(factor, 0.05, 1.0);
            return new ColorRGB((byte)(R * factor), (byte)(G * factor), (byte)(B * factor));
        }
    }

    // 픽셀 버퍼 렌더러 (반블록 '▀'을 이용해 1글자에 세로 2픽셀 표현)
    public class PixelScreen
    {
        public int Width { get; }
        public int Height { get; } // 실제 픽셀 높이 (콘솔 줄 수의 2배)
        private readonly ColorRGB[,] _buffer;

        public PixelScreen(int width, int height)
        {
            Width = width;
            Height = height;
            _buffer = new ColorRGB[width, height];
        }

        public void SetPixel(int x, int y, ColorRGB color)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
                _buffer[x, y] = color;
        }

        public void Clear(ColorRGB color)
        {
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    _buffer[x, y] = color;
        }

        public void Render()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("\x1b[H"); // 커서를 좌측 상단(0,0)으로 이동

            for (int y = 0; y < Height; y += 2)
            {
                for (int x = 0; x < Width; x++)
                {
                    ColorRGB top = _buffer[x, y];
                    ColorRGB bottom = (y + 1 < Height) ? _buffer[x, y + 1] : top;

                    // 전경색(윗픽셀) + 배경색(아랫픽셀) ANSI 트루컬러 코드
                    sb.Append($"\x1b[38;2;{top.R};{top.G};{top.B}m");
                    sb.Append($"\x1b[48;2;{bottom.R};{bottom.G};{bottom.B}m▀");
                }
                sb.Append("\x1b[0m\n");
            }
            Console.Write(sb.ToString());
        }
    }

    class Program
    {
        // ANSI 컬러 활성화용 Windows API
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GetStdHandle(int nStdHandle);
        [DllImport("kernel32.dll")]
        static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);
        [DllImport("kernel32.dll")]
        static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

        // 화면 해상도 (가로 100픽셀, 세로 60픽셀 -> 콘솔 100x30 크기)
        const int ScreenWidth = 100;
        const int ScreenHeight = 60;

        static SceneType currentScene = SceneType.Title;
        static PixelScreen screen = new PixelScreen(ScreenWidth, ScreenHeight);

        // 미로 데이터 (1: 벽, 2: 출구, 0: 길)
        static readonly int[,] Map =
        {
            {1,1,1,1,1,1,1,1,1,1,1,1},
            {1,0,0,0,1,0,0,0,0,0,0,1},
            {1,0,1,0,1,0,1,1,1,1,0,1},
            {1,0,1,0,0,0,0,0,0,1,0,1},
            {1,0,1,1,1,1,1,1,0,1,0,1},
            {1,0,0,0,0,0,0,1,0,0,0,1},
            {1,1,1,1,1,1,0,1,1,1,0,1},
            {1,0,0,0,0,0,0,0,0,1,0,1},
            {1,0,1,1,1,1,1,1,0,1,2,1},
            {1,1,1,1,1,1,1,1,1,1,1,1}
        };

        // 플레이어 상태
        static double playerX = 1.5;
        static double playerY = 1.5;
        static double playerAngle = 0.0;
        static double clearTime = 0.0;
        static string lastInputDebug = "None";

        static void EnableVirtualTerminal()
        {
            var handle = GetStdHandle(-11);
            GetConsoleMode(handle, out uint mode);
            SetConsoleMode(handle, mode | 0x0004);
        }

        static void Main()
        {
            EnableVirtualTerminal();
            Console.CursorVisible = false;
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                Console.SetWindowSize(ScreenWidth + 2, (ScreenHeight / 2) + 5);
            }
            catch { /* Windows 터미널 등 크기 강제 조정이 안 되는 환경 예외 무시 */ }

            Stopwatch sw = Stopwatch.StartNew();
            double lastTime = sw.Elapsed.TotalSeconds;

            while (true)
            {
                double currentTime = sw.Elapsed.TotalSeconds;
                double deltaTime = currentTime - lastTime;
                lastTime = currentTime;

                InputManager.Update();

                if (InputManager.GetKeyState(ConsoleKey.Escape) == InputState.Pressed)
                    break;

                switch (currentScene)
                {
                    case SceneType.Title:
                        UpdateTitle();
                        break;
                    case SceneType.Game:
                        UpdateGame(deltaTime);
                        break;
                    case SceneType.Result:
                        UpdateResult();
                        break;
                }

                // 약 60 FPS 유지
                Thread.Sleep(16);
            }
        }

        // ================= [1. 타이틀 화면] =================
        static void UpdateTitle()
        {
            // 배경 픽셀 그라데이션 연출
            for (int y = 0; y < ScreenHeight; y++)
            {
                byte blue = (byte)(30 + (y * 150 / ScreenHeight));
                for (int x = 0; x < ScreenWidth; x++)
                {
                    screen.SetPixel(x, y, new ColorRGB(10, 20, blue));
                }
            }

            screen.Render();
            Console.WriteLine("====================================================================================================");
            Console.WriteLine(" [TITLE SCENE]  3D PIXEL MAZE (.NET 9.0)  |  조작: WASD / 방향키  |  시작: SPACE 키를 눌렀다 떼세요! ");
            Console.WriteLine("====================================================================================================");

            // Spacebar를 '뗐을 때(Released)' 게임 시작
            var spaceState = InputManager.GetKeyState(ConsoleKey.Spacebar);
            if (spaceState == InputState.Pressed)
            {
                Console.WriteLine(" -> Spacebar 눌림 (Pressed) 감지! 떼면 시작합니다...       ");
            }
            else if (spaceState == InputState.Released)
            {
                // 플레이어 초기화 후 게임 장면 전환
                playerX = 1.5;
                playerY = 1.5;
                playerAngle = 0.0;
                clearTime = 0.0;
                Console.Clear();
                currentScene = SceneType.Game;
            }
        }

        // ================= [2. 게임 화면 (레이캐스팅 & 충돌)] =================
        static void UpdateGame(double dt)
        {
            clearTime += dt;
            double moveSpeed = 3.5 * dt;
            double rotSpeed = 2.5 * dt;

            // 입력 상태 확인 (Pressed 또는 Held일 때 이동)
            bool moveForward = IsActive(ConsoleKey.W) || IsActive(ConsoleKey.UpArrow);
            bool moveBackward = IsActive(ConsoleKey.S) || IsActive(ConsoleKey.DownArrow);
            bool turnLeft = IsActive(ConsoleKey.A) || IsActive(ConsoleKey.LeftArrow);
            bool turnRight = IsActive(ConsoleKey.D) || IsActive(ConsoleKey.RightArrow);

            // 디버깅용 입력 상태 텍스트 표시
            var wState = InputManager.GetKeyState(ConsoleKey.W);
            if (wState != InputState.None) lastInputDebug = $"W Key: {wState}";

            if (turnLeft) playerAngle -= rotSpeed;
            if (turnRight) playerAngle += rotSpeed;

            double dirX = Math.Cos(playerAngle);
            double dirY = Math.Sin(playerAngle);

            double nextX = playerX;
            double nextY = playerY;

            if (moveForward)
            {
                nextX += dirX * moveSpeed;
                nextY += dirY * moveSpeed;
            }
            if (moveBackward)
            {
                nextX -= dirX * moveSpeed;
                nextY -= dirY * moveSpeed;
            }

            // 벽 충돌 감지 (슬라이딩 충돌 처리: X축, Y축 개별 검사)
            double margin = 0.2; // 벽과 부딪힐 때 여유 거리
            int checkX = (int)(nextX + (nextX > playerX ? margin : -margin));
            int checkY = (int)(nextY + (nextY > playerY ? margin : -margin));

            if (Map[(int)playerY, checkX] != 1)
                playerX = nextX;

            if (Map[checkY, (int)playerX] != 1)
                playerY = nextY;

            // 출구(2) 도달 체크
            if (Map[(int)playerY, (int)playerX] == 2)
            {
                Console.Clear();
                currentScene = SceneType.Result;
                return;
            }

            // 픽셀 단위 3D 깊이 렌더링 (Raycasting)
            Render3DMaze();
            screen.Render();

            Console.WriteLine($" [GAME SCENE] 시간: {clearTime:F2}초 | 위치: ({playerX:F1}, {playerY:F1}) | 입력상태 예시: {lastInputDebug,-20}");
            Console.WriteLine(" 목표: 초록색 출구를 찾으세요! (벽에 닿으면 막힙니다 / ESC: 종료)                                    ");
        }

        static bool IsActive(ConsoleKey key)
        {
            var state = InputManager.GetKeyState(key);
            return state == InputState.Pressed || state == InputState.Held;
        }

        static void Render3DMaze()
        {
            double fov = Math.PI / 3.0; // 시야각 60도
            double maxDepth = 12.0;

            for (int x = 0; x < ScreenWidth; x++)
            {
                // 각 픽셀 열마다 광선(Ray) 각도 계산
                double rayAngle = (playerAngle - fov / 2.0) + ((double)x / ScreenWidth) * fov;
                double eyeX = Math.Cos(rayAngle);
                double eyeY = Math.Sin(rayAngle);

                double distanceToWall = 0.0;
                bool hitWall = false;
                int hitTileType = 0;
                bool isBoundary = false;

                while (!hitWall && distanceToWall < maxDepth)
                {
                    distanceToWall += 0.05;
                    int testX = (int)(playerX + eyeX * distanceToWall);
                    int testY = (int)(playerY + eyeY * distanceToWall);

                    if (testX < 0 || testX >= Map.GetLength(1) || testY < 0 || testY >= Map.GetLength(0))
                    {
                        hitWall = true;
                        distanceToWall = maxDepth;
                    }
                    else
                    {
                        int tile = Map[testY, testX];
                        if (tile == 1 || tile == 2)
                        {
                            hitWall = true;
                            hitTileType = tile;

                            // 블록 모서리 테두리 감지 (깊이감 및 입체감 강조)
                            double blockMidX = testX + 0.5;
                            double blockMidY = testY + 0.5;
                            double testPointX = playerX + eyeX * distanceToWall;
                            double testPointY = playerY + eyeY * distanceToWall;
                            double testAngle = Math.Atan2(testPointY - blockMidY, testPointX - blockMidX);

                            if (Math.Abs(testAngle) < Math.PI * 0.25 || Math.Abs(testAngle) > Math.PI * 0.75)
                                isBoundary = Math.Abs(testPointY - Math.Round(testPointY)) < 0.04;
                            else
                                isBoundary = Math.Abs(testPointX - Math.Round(testPointX)) < 0.04;
                        }
                    }
                }

                // 어안 렌즈 왜곡 보정
                double correctedDist = distanceToWall * Math.Cos(rayAngle - playerAngle);
                int ceiling = (int)((ScreenHeight / 2.0) - ScreenHeight / correctedDist);
                int floor = ScreenHeight - ceiling;

                // 거리에 따른 깊이(명암) 계수 계산 (가까우면 1.0, 멀면 어두워짐)
                double depthShade = 1.0 - (correctedDist / maxDepth);

                // 기본 벽 색상 (일반 벽: 푸른빛 회색, 출구: 에메랄드 그린)
                ColorRGB baseWallColor = (hitTileType == 2)
                    ? new ColorRGB(40, 240, 100)
                    : new ColorRGB(110, 160, 230);

                if (isBoundary) baseWallColor = new ColorRGB(20, 30, 50); // 모서리 음영

                ColorRGB shadedWall = baseWallColor.ApplyDepth(depthShade);

                for (int y = 0; y < ScreenHeight; y++)
                {
                    if (y < ceiling)
                    {
                        // 천장 픽셀 (깊이 그라데이션)
                        double ceilShade = 1.0 - ((double)y / (ScreenHeight / 2.0));
                        screen.SetPixel(x, y, new ColorRGB(30, 35, 50).ApplyDepth(ceilShade * 0.7));
                    }
                    else if (y >= ceiling && y <= floor)
                    {
                        // 벽 픽셀
                        screen.SetPixel(x, y, shadedWall);
                    }
                    else
                    {
                        // 바닥 픽셀 (멀리 갈수록 어두워지는 깊이 표현)
                        double floorShade = ((double)y - ScreenHeight / 2.0) / (ScreenHeight / 2.0);
                        screen.SetPixel(x, y, new ColorRGB(140, 110, 80).ApplyDepth(floorShade));
                    }
                }
            }
        }

        // ================= [3. 결과 화면] =================
        static void UpdateResult()
        {
            // 축하 황금빛 픽셀 패턴
            for (int y = 0; y < ScreenHeight; y++)
            {
                for (int x = 0; x < ScreenWidth; x++)
                {
                    byte r = (byte)(180 + ((x + y) % 50));
                    byte g = (byte)(140 + ((x * y) % 50));
                    screen.SetPixel(x, y, new ColorRGB(r, g, 30));
                }
            }

            screen.Render();
            Console.WriteLine("====================================================================================================");
            Console.WriteLine($" [RESULT SCENE]  미로 탈출 성공!  |  최종 클리어 기록: {clearTime:F2} 초                           ");
            Console.WriteLine(" 다시 시작하려면 ENTER 키를 누르세요 (Pressed) / 종료하려면 ESC                                     ");
            Console.WriteLine("====================================================================================================");

            // Enter를 '눌렀을 때(Pressed)' 타이틀 화면으로 복귀
            if (InputManager.GetKeyState(ConsoleKey.Enter) == InputState.Pressed)
            {
                Console.Clear();
                currentScene = SceneType.Title;
            }
        }
    }
}
