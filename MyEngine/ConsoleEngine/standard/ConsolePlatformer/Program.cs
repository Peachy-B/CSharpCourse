using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace ConsolePlatformer
{
    enum GameScene { Title, Play, Result }

    struct Particle
    {
        public float X, Y, VX, VY, Life;
        public char Symbol;
        public ConsoleColor Color;
    }

    struct Platform
    {
        public int X, Y, Width;
        public Platform(int x, int y, int width) { X = x; Y = y; Width = width; }
    }

    struct Coin
    {
        public int X, Y;
        public bool Collected;
        public Coin(int x, int y) { X = x; Y = y; Collected = false; }
    }

    class Program
    {
        // 논리 화면 크기 (가로 1칸 = 콘솔 2칸으로 렌더링하여 1:1 정사각형 비율 맞춤)
        const int ViewWidth = 50;
        const int ViewHeight = 25;
        const int ConsoleWidth = ViewWidth * 2; // 100 cols
        const int ConsoleHeight = ViewHeight;

        // 20초 주행 기준 맵 크기 (속도 12 units/sec * 20 sec = 240 units)
        const float PlayerSpeed = 12.0f;
        const int MapWidth = 240;
        const int GoalX = 232;

        // 더블 버퍼용 배열
        static char[,] frontChar = new char[ConsoleWidth, ConsoleHeight];
        static char[,] backChar = new char[ConsoleWidth, ConsoleHeight];
        static ConsoleColor[,] frontColor = new ConsoleColor[ConsoleWidth, ConsoleHeight];
        static ConsoleColor[,] backColor = new ConsoleColor[ConsoleWidth, ConsoleHeight];

        // 게임 상태 변수
        static GameScene currentScene = GameScene.Title;
        static float playerX, playerY, playerVX, playerVY;
        static bool isGrounded;
        static int jumpCount;
        const int MaxJumps = 2; // 더블 점프 지원
        static bool wasJumpKeyPressed;

        static int score;
        static float elapsedTime;
        static bool isClear;

        // 카메라 & 게임 주스 변수
        static float camX;
        static float shakeTimer;
        static float hitstopTimer;
        static Random rng = new Random();

        static List<Platform> platforms = new List<Platform>();
        static List<Coin> coins = new List<Coin>();
        static List<Particle> particles = new List<Particle>();
        static Queue<(float x, float y)> trails = new Queue<(float, float)>();

        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);

        static bool IsKeyDown(ConsoleKey key) => (GetAsyncKeyState((int)key) & 0x8000) != 0;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;
            try
            {
                Console.SetWindowSize(ConsoleWidth, ConsoleHeight + 1);
                Console.SetBufferSize(ConsoleWidth, ConsoleHeight + 1);
            }
            catch { }

            InitBuffers();

            Stopwatch sw = Stopwatch.StartNew();
            double lastTime = sw.Elapsed.TotalSeconds;

            while (true)
            {
                double now = sw.Elapsed.TotalSeconds;
                float dt = (float)(now - lastTime);
                lastTime = now;
                if (dt > 0.05f) dt = 0.05f;

                ClearBackBuffer();

                switch (currentScene)
                {
                    case GameScene.Title:
                        UpdateTitle();
                        RenderTitle();
                        break;
                    case GameScene.Play:
                        UpdatePlay(dt);
                        RenderPlay();
                        break;
                    case GameScene.Result:
                        UpdateResult();
                        RenderResult();
                        break;
                }

                PresentBuffer();
                Thread.Sleep(16);
            }
        }

        static void InitBuffers()
        {
            for (int y = 0; y < ConsoleHeight; y++)
            {
                for (int x = 0; x < ConsoleWidth; x++)
                {
                    frontChar[x, y] = '\0';
                    backChar[x, y] = ' ';
                    frontColor[x, y] = ConsoleColor.Black;
                    backColor[x, y] = ConsoleColor.Black;
                }
            }
        }

        static void ClearBackBuffer()
        {
            for (int y = 0; y < ConsoleHeight; y++)
            {
                for (int x = 0; x < ConsoleWidth; x++)
                {
                    backChar[x, y] = ' ';
                    backColor[x, y] = ConsoleColor.Gray;
                }
            }
        }

        static void PresentBuffer()
        {
            ConsoleColor currentFg = Console.ForegroundColor;

            for (int y = 0; y < ConsoleHeight; y++)
            {
                for (int x = 0; x < ConsoleWidth; x++)
                {
                    if (backChar[x, y] == '\0')
                    {
                        frontChar[x, y] = '\0';
                        continue;
                    }

                    if (frontChar[x, y] != backChar[x, y] || frontColor[x, y] != backColor[x, y])
                    {
                        Console.SetCursorPosition(x, y);
                        if (currentFg != backColor[x, y])
                        {
                            currentFg = backColor[x, y];
                            Console.ForegroundColor = currentFg;
                        }
                        Console.Write(backChar[x, y]);

                        frontChar[x, y] = backChar[x, y];
                        frontColor[x, y] = backColor[x, y];
                    }
                }
            }
        }

        static void DrawTile(int logicalX, int logicalY, char leftChar, char rightChar, ConsoleColor color)
        {
            int sx = logicalX * 2;
            int sy = logicalY;
            if (sy < 0 || sy >= ConsoleHeight) return;

            if (sx >= 0 && sx < ConsoleWidth)
            {
                backChar[sx, sy] = leftChar;
                backColor[sx, sy] = color;
            }
            if (sx + 1 >= 0 && sx + 1 < ConsoleWidth)
            {
                backChar[sx + 1, sy] = rightChar;
                backColor[sx + 1, sy] = color;
            }
        }

        static bool IsWideChar(char c)
        {
            return (c >= 0xAC00 && c <= 0xD7A3) ||
                   (c >= 0x1100 && c <= 0x11FF) ||
                   (c >= 0x3130 && c <= 0x318F) ||
                   (c >= 0x3000 && c <= 0x9FFF) ||
                   (c >= 0xFF01 && c <= 0xFF60);
        }

        static void DrawText(int screenX, int screenY, string text, ConsoleColor color)
        {
            if (screenY < 0 || screenY >= ConsoleHeight) return;
            int cursorX = screenX;

            foreach (char c in text)
            {
                if (cursorX >= ConsoleWidth) break;

                if (IsWideChar(c))
                {
                    if (cursorX + 1 >= ConsoleWidth) break;

                    if (cursorX >= 0)
                    {
                        backChar[cursorX, screenY] = c;
                        backColor[cursorX, screenY] = color;

                        backChar[cursorX + 1, screenY] = '\0';
                        backColor[cursorX + 1, screenY] = color;
                    }
                    cursorX += 2;
                }
                else
                {
                    if (cursorX >= 0)
                    {
                        backChar[cursorX, screenY] = c;
                        backColor[cursorX, screenY] = color;
                    }
                    cursorX += 1;
                }
            }
        }

        static int GetDisplayWidth(string text)
        {
            int width = 0;
            foreach (char c in text)
                width += IsWideChar(c) ? 2 : 1;
            return width;
        }

        #region 1. 타이틀 씬 (Title Scene)
        static void UpdateTitle()
        {
            if (IsKeyDown(ConsoleKey.Enter) || IsKeyDown(ConsoleKey.Spacebar))
            {
                StartNewGame();
                currentScene = GameScene.Play;
                wasJumpKeyPressed = true;
                Thread.Sleep(150);
            }
        }

        static void RenderTitle()
        {
            string slashArt = "///   \\\\\\   2D CONSOLE PLATFORMER   ///   \\\\\\";
            DrawText((ConsoleWidth - GetDisplayWidth(slashArt)) / 2, 5, slashArt, ConsoleColor.Cyan);

            string title = "[ RUNNER 20: DOUBLE JUMP EDITION ]";
            DrawText((ConsoleWidth - GetDisplayWidth(title)) / 2, 8, title, ConsoleColor.Yellow);

            string guide1 = "이동: A / D 또는 좌우 방향키  |  더블 점프: W / Space / 위 방향키 (최대 2회)";
            string guide2 = "목표: 20초 분량(240m)의 코스를 주파하고 깃발에 도달하세요!";
            string startMsg = ">>> [ENTER] 또는 [SPACE] 를 눌러 시작 <<<";

            DrawText((ConsoleWidth - GetDisplayWidth(guide1)) / 2, 13, guide1, ConsoleColor.White);
            DrawText((ConsoleWidth - GetDisplayWidth(guide2)) / 2, 15, guide2, ConsoleColor.Gray);
            DrawText((ConsoleWidth - GetDisplayWidth(startMsg)) / 2, 19, startMsg, ConsoleColor.Green);
        }
        #endregion

        #region 2. 게임 플레이 씬 (Play Scene)
        static void StartNewGame()
        {
            playerX = 4;
            playerY = 18;
            playerVX = 0;
            playerVY = 0;
            isGrounded = false;
            jumpCount = 0;
            wasJumpKeyPressed = false;
            score = 0;
            elapsedTime = 0;
            isClear = false;
            camX = 0;
            shakeTimer = 0;
            hitstopTimer = 0;

            platforms.Clear();
            coins.Clear();
            particles.Clear();
            trails.Clear();

            // 240 유닛 길이의 맵 구성
            platforms.Add(new Platform(0, 22, 35));
            platforms.Add(new Platform(38, 20, 25));
            platforms.Add(new Platform(66, 18, 20));
            platforms.Add(new Platform(89, 21, 30));
            platforms.Add(new Platform(122, 19, 18));
            platforms.Add(new Platform(143, 16, 22));
            platforms.Add(new Platform(168, 20, 28));
            platforms.Add(new Platform(199, 18, 45));

            // 공중 보조 발판 및 더블 점프용 높은 코인 배치
            for (int x = 15; x < GoalX; x += 14)
            {
                int py = 12 + (x % 3) * 2;
                platforms.Add(new Platform(x, py, 6));
                coins.Add(new Coin(x + 2, py - 2));
                coins.Add(new Coin(x + 3, py - 4)); // 더블 점프로 도달 가능한 보너스 코인
            }
        }

        static void UpdatePlay(float dt)
        {
            if (hitstopTimer > 0)
            {
                hitstopTimer -= dt;
                return;
            }

            elapsedTime += dt;
            if (shakeTimer > 0) shakeTimer -= dt;

            // 좌우 이동
            float moveDir = 0;
            if (IsKeyDown(ConsoleKey.A) || IsKeyDown(ConsoleKey.LeftArrow)) moveDir -= 1;
            if (IsKeyDown(ConsoleKey.D) || IsKeyDown(ConsoleKey.RightArrow)) moveDir += 1;

            playerVX = moveDir * PlayerSpeed;
            playerX += playerVX * dt;
            if (playerX < 1) playerX = 1;

            // 더블 점프 입력 (키를 새로 누를 때만 발동)
            bool jumpKeyDown = IsKeyDown(ConsoleKey.Spacebar) || IsKeyDown(ConsoleKey.W) || IsKeyDown(ConsoleKey.UpArrow);
            if (jumpKeyDown && !wasJumpKeyPressed && jumpCount < MaxJumps)
            {
                if (jumpCount == 0)
                {
                    playerVY = -23.0f;
                    SpawnParticles(playerX, playerY + 1, 6, '^', ConsoleColor.White);
                }
                else
                {
                    // 2단 점프: 공중 발판 이펙트 및 상승력 부여
                    playerVY = -21.0f;
                    SpawnParticles(playerX, playerY + 1, 9, '*', ConsoleColor.Cyan);
                }
                isGrounded = false;
                jumpCount++;
            }
            wasJumpKeyPressed = jumpKeyDown;

            // 중력 및 플랫폼 스냅 충돌 처리
            float prevY = playerY;
            playerVY += 58.0f * dt;
            playerY += playerVY * dt;

            bool wasGrounded = isGrounded;
            isGrounded = false;

            if (playerVY >= 0)
            {
                int px = (int)MathF.Round(playerX);
                foreach (var plat in platforms)
                {
                    if (px >= plat.X && px < plat.X + plat.Width)
                    {
                        if (prevY + 1 <= plat.Y + 0.5f && playerY + 1 >= plat.Y)
                        {
                            float impactVelocity = playerVY;
                            playerY = plat.Y - 1;
                            playerVY = 0;
                            isGrounded = true;
                            jumpCount = 0; // 착지 시 점프 횟수 초기화

                            if (!wasGrounded)
                            {
                                // 높은 곳에서 떨어질 때만 아주 약하게 흔들림 적용
                                if (impactVelocity > 28.0f)
                                {
                                    shakeTimer = 0.035f;
                                }
                                SpawnParticles(playerX, playerY + 1, 4, '.', ConsoleColor.DarkGray);
                            }
                            break;
                        }
                    }
                }
            }

            // 잔상(Trail) 업데이트
            if (MathF.Abs(playerVX) > 0.1f || !isGrounded)
            {
                trails.Enqueue((playerX, playerY));
                if (trails.Count > 5) trails.Dequeue();
            }
            else if (trails.Count > 0)
            {
                trails.Dequeue();
            }

            // 코인 획득 판정
            int playerCellX = (int)MathF.Round(playerX);
            int playerCellY = (int)MathF.Round(playerY);
            for (int i = 0; i < coins.Count; i++)
            {
                if (!coins[i].Collected &&
                    Math.Abs(coins[i].X - playerCellX) <= 1 &&
                    Math.Abs(coins[i].Y - playerCellY) <= 1)
                {
                    var c = coins[i];
                    c.Collected = true;
                    coins[i] = c;

                    score += 100;
                    hitstopTimer = 0.03f;
                    shakeTimer = 0.035f;
                    SpawnParticles(c.X, c.Y, 8, '+', ConsoleColor.Yellow);
                }
            }

            // 파티클 업데이트
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                var p = particles[i];
                p.X += p.VX * dt;
                p.Y += p.VY * dt;
                p.VY += 25.0f * dt;
                p.Life -= dt;
                if (p.Life <= 0) particles.RemoveAt(i);
                else particles[i] = p;
            }

            // 데드존 + 스무싱 카메라 추적
            float camCenter = camX + ViewWidth * 0.4f;
            float deadzoneHalf = 5.0f;
            float targetCamX = camX;

            if (playerX > camCenter + deadzoneHalf)
                targetCamX = playerX - (ViewWidth * 0.4f + deadzoneHalf);
            else if (playerX < camCenter - deadzoneHalf)
                targetCamX = playerX - (ViewWidth * 0.4f - deadzoneHalf);

            targetCamX = Math.Clamp(targetCamX, 0, MapWidth - ViewWidth);
            camX += (targetCamX - camX) * 10.0f * dt;

            // 낙사 및 골인 판정
            if (playerY > ViewHeight + 2)
            {
                isClear = false;
                currentScene = GameScene.Result;
            }
            else if (playerX >= GoalX)
            {
                isClear = true;
                score += Math.Max(0, (int)((25.0f - elapsedTime) * 50));
                currentScene = GameScene.Result;
            }
        }

        static void SpawnParticles(float x, float y, int count, char symbol, ConsoleColor color)
        {
            for (int i = 0; i < count; i++)
            {
                particles.Add(new Particle
                {
                    X = x,
                    Y = y,
                    VX = (float)(rng.NextDouble() * 16 - 8),
                    VY = (float)(rng.NextDouble() * -12 - 2),
                    Life = 0.25f + (float)rng.NextDouble() * 0.2f,
                    Symbol = symbol,
                    Color = color
                });
            }
        }

        static void RenderPlay()
        {
            // 미세 가로 흔들림(ShakeX)만 적용하여 어지러움 최소화
            int shakeX = 0;
            if (shakeTimer > 0)
            {
                shakeX = rng.Next(-1, 2);
            }

            int offsetCamX = (int)MathF.Round(camX) + shakeX;

            // 배경 산맥 (패럴랙스 스크롤)
            for (int i = 0; i < 15; i++)
            {
                int bgX = (i * 18) - (int)(camX * 0.3f);
                if (bgX > -5 && bgX < ViewWidth + 5)
                {
                    DrawTile(bgX, 14, '/', '\\', ConsoleColor.DarkCyan);
                    DrawTile(bgX - 1, 15, '/', ' ', ConsoleColor.DarkCyan);
                    DrawTile(bgX + 1, 15, ' ', '\\', ConsoleColor.DarkCyan);
                }
            }

            // 플랫폼 렌더링
            foreach (var plat in platforms)
            {
                for (int i = 0; i < plat.Width; i++)
                {
                    int screenX = (plat.X + i) - offsetCamX;
                    if (screenX >= -1 && screenX <= ViewWidth)
                    {
                        DrawTile(screenX, plat.Y, '[', ']', ConsoleColor.DarkGreen);
                    }
                }
            }

            // 골인 깃발 렌더링
            int goalScreenX = GoalX - offsetCamX;
            for (int y = 10; y <= 17; y++)
            {
                DrawTile(goalScreenX, y, '|', '|', ConsoleColor.White);
            }
            DrawTile(goalScreenX + 1, 10, '>', '>', ConsoleColor.Red);
            DrawTile(goalScreenX + 1, 11, '>', '>', ConsoleColor.Red);

            // 코인 렌더링
            foreach (var c in coins)
            {
                if (!c.Collected)
                {
                    int cx = c.X - offsetCamX;
                    DrawTile(cx, c.Y, '(', ')', ConsoleColor.Yellow);
                }
            }

            // 플레이어 잔상 렌더링
            foreach (var t in trails)
            {
                int tx = (int)MathF.Round(t.x) - offsetCamX;
                int ty = (int)MathF.Round(t.y);
                DrawTile(tx, ty, ':', ':', ConsoleColor.DarkBlue);
            }

            // 파티클 렌더링
            foreach (var p in particles)
            {
                int px = (int)MathF.Round(p.X) - offsetCamX;
                int py = (int)MathF.Round(p.Y);
                DrawTile(px, py, p.Symbol, ' ', p.Color);
            }

            // 플레이어 렌더링 (2단 점프 사용 시 색상 강조)
            int pScreenX = (int)MathF.Round(playerX) - offsetCamX;
            int pScreenY = (int)MathF.Round(playerY);
            ConsoleColor playerColor = (jumpCount == 2) ? ConsoleColor.Yellow : ConsoleColor.Cyan;
            DrawTile(pScreenX, pScreenY, '@', '@', playerColor);

            // 상단 HUD (남은 점프 횟수 표시 추가)
            int progress = Math.Clamp((int)((playerX / GoalX) * 100), 0, 100);
            int jumpsLeft = MaxJumps - jumpCount;
            string hud = $"TIME: {elapsedTime:F1}s | SCORE: {score} | JUMP: {jumpsLeft}/{MaxJumps} | DIST: {progress}% | C:\\\\\\GAME\\\\\\RUN";
            DrawText(2, 1, hud, ConsoleColor.White);
        }
        #endregion

        #region 3. 결과 씬 (Result Scene)
        static void UpdateResult()
        {
            if (IsKeyDown(ConsoleKey.R))
            {
                StartNewGame();
                currentScene = GameScene.Play;
                Thread.Sleep(150);
            }
            else if (IsKeyDown(ConsoleKey.T))
            {
                currentScene = GameScene.Title;
                Thread.Sleep(150);
            }
        }

        static void RenderResult()
        {
            string banner = isClear ? "=== STAGE CLEAR! ===" : "=== GAME OVER (FELL INTO PIT) ===";
            ConsoleColor bannerColor = isClear ? ConsoleColor.Green : ConsoleColor.Red;

            DrawText((ConsoleWidth - GetDisplayWidth(banner)) / 2, 7, banner, bannerColor);

            string timeStat = $"주행 시간: {elapsedTime:F2} 초 (목표 기준: 20.00 초)";
            string scoreStat = $"최종 점수: {score} 점";
            string retryMsg = "[R] 다시 도전하기   |   [T] 타이틀 화면으로";

            DrawText((ConsoleWidth - GetDisplayWidth(timeStat)) / 2, 11, timeStat, ConsoleColor.White);
            DrawText((ConsoleWidth - GetDisplayWidth(scoreStat)) / 2, 13, scoreStat, ConsoleColor.Yellow);
            DrawText((ConsoleWidth - GetDisplayWidth(retryMsg)) / 2, 17, retryMsg, ConsoleColor.Cyan);
        }
        #endregion
    }
}
