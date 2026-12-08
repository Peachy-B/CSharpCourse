using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace MazeRoguelike
{
    public enum TileType
    {
        Void,       // '  ' (미개척 빈 공간)
        Wall,       // '##' (벽)
        Floor,      // '..' (방 바닥)
        Corridor,   // '++' (통로)
        Door,       // '[]' (출구/입구 문)
        Monster,    // 'MM' (몬스터 전투)
        Trap,       // '^^' (함정)
        Heal,       // 'HH' (체력 회복)
        Treasure,   // '$$' (보물 상자)
        Boss        // 'BB' (보스)
    }

    public enum RoomType
    {
        Start,
        Normal,
        Monster,
        Trap,
        Heal,
        Treasure,
        Boss
    }

    public class Room
    {
        public int Id { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public RoomType Type { get; set; }
        public bool EventTriggered { get; set; }

        public int CenterX => X + Width / 2;
        public int CenterY => Y + Height / 2;
        public int Right => X + Width - 1;
        public int Bottom => Y + Height - 1;
    }

    /// <summary>
    /// Windows Console API 기반 더블 버퍼 + 한글 전각(2칸 폭) 보정 렌더러
    /// </summary>
    public class ConsoleDoubleBuffer : IDisposable
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct Coord
        {
            public short X;
            public short Y;
            public Coord(short x, short y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
        public struct CharInfo
        {
            [FieldOffset(0)] public char UnicodeChar;
            [FieldOffset(2)] public short Attributes;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SmallRect
        {
            public short Left;
            public short Top;
            public short Right;
            public short Bottom;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateConsoleScreenBuffer(
            uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwFlags, IntPtr lpScreenBufferData);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetConsoleActiveScreenBuffer(IntPtr hConsoleOutput);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool WriteConsoleOutputW(
            IntPtr hConsoleOutput, CharInfo[] lpBuffer, Coord dwBufferSize, Coord dwBufferCoord, ref SmallRect lpWriteRegion);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetConsoleScreenBufferSize(IntPtr hConsoleOutput, Coord dwSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetConsoleWindowInfo(IntPtr hConsoleOutput, bool bAbsolute, ref SmallRect lpConsoleWindow);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        private const uint GENERIC_READ = 0x80000000;
        private const uint GENERIC_WRITE = 0x40000000;
        private const uint CONSOLE_TEXTMODE_BUFFER = 1;

        // 콘솔 셀 플래그 (한글 전각 문자 깨짐 방지용)
        private const short COMMON_LVB_LEADING_BYTE = 0x0100;
        private const short COMMON_LVB_TRAILING_BYTE = 0x0200;

        private readonly IntPtr[] _buffers = new IntPtr[2];
        private int _activeBufferIndex = 0;
        private readonly CharInfo[] _charBuffer;
        public readonly int Width;
        public readonly int Height;

        public ConsoleDoubleBuffer(int width, int height)
        {
            Width = width;
            Height = height;
            _charBuffer = new CharInfo[width * height];

            for (int i = 0; i < 2; i++)
            {
                _buffers[i] = CreateConsoleScreenBuffer(
                    GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, CONSOLE_TEXTMODE_BUFFER, IntPtr.Zero);

                SmallRect tinyWindow = new SmallRect { Left = 0, Top = 0, Right = 1, Bottom = 1 };
                SetConsoleWindowInfo(_buffers[i], true, ref tinyWindow);

                Coord bufferSize = new Coord((short)width, (short)height);
                SetConsoleScreenBufferSize(_buffers[i], bufferSize);

                SmallRect windowSize = new SmallRect { Left = 0, Top = 0, Right = (short)(width - 1), Bottom = (short)(height - 1) };
                SetConsoleWindowInfo(_buffers[i], true, ref windowSize);
            }

            SetConsoleActiveScreenBuffer(_buffers[_activeBufferIndex]);
        }

        public void Clear(short attributes = 0x07)
        {
            for (int i = 0; i < _charBuffer.Length; i++)
            {
                _charBuffer[i].UnicodeChar = ' ';
                _charBuffer[i].Attributes = attributes;
            }
        }

        /// <summary>
        /// 한글/전각 문자 여부 판별 (콘솔 2셀 차지)
        /// </summary>
        private static bool IsWideChar(char c)
        {
            return (c >= 0xAC00 && c <= 0xD7A3) || // 한글 완성형
                   (c >= 0x1100 && c <= 0x11FF) || // 한글 자모
                   (c >= 0x3130 && c <= 0x318F) || // 한글 호환 자모
                   (c >= 0x3000 && c <= 0x9FFF) || // 한중일 기호 및 한자
                   (c >= 0xFF01 && c <= 0xFF60);   // 전각 영숫자/기호
        }

        /// <summary>
        /// 한글(전각 2셀)과 영문/숫자(반각 1셀)를 정확히 구분하여 버퍼에 기록합니다.
        /// </summary>
        public void DrawString(int x, int y, string text, short attributes = 0x07)
        {
            if (y < 0 || y >= Height || string.IsNullOrEmpty(text)) return;

            int curX = x;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (ch < 32) ch = ' '; // 제어 문자 방지

                bool isWide = IsWideChar(ch);
                int charWidth = isWide ? 2 : 1;

                if (curX < 0)
                {
                    curX += charWidth;
                    continue;
                }

                // 화면 끝을 넘어가면 중단 (전각 문자가 마지막 1칸에 걸치면 잘림 방지를 위해 중단)
                if (curX + charWidth > Width)
                {
                    break;
                }

                int idx = y * Width + curX;
                if (isWide)
                {
                    // 한글 등 2칸 문자는 Leading Byte + Trailing Byte 페어로 기록해야 깨지지 않음
                    _charBuffer[idx].UnicodeChar = ch;
                    _charBuffer[idx].Attributes = (short)(attributes | COMMON_LVB_LEADING_BYTE);

                    _charBuffer[idx + 1].UnicodeChar = ch;
                    _charBuffer[idx + 1].Attributes = (short)(attributes | COMMON_LVB_TRAILING_BYTE);
                }
                else
                {
                    _charBuffer[idx].UnicodeChar = ch;
                    _charBuffer[idx].Attributes = attributes;
                }

                curX += charWidth;
            }
        }

        // 가로:세로 = 2:1 비율 보정 타일 출력 (항상 순수 ASCII 2글자 사용)
        public void DrawTile2x1(int tileX, int tileY, string twoCharSymbol, short attributes)
        {
            int screenX = tileX * 2;
            int screenY = tileY;
            if (screenX < 0 || screenX + 1 >= Width || screenY < 0 || screenY >= Height) return;

            char c0 = twoCharSymbol.Length > 0 && twoCharSymbol[0] >= 32 ? twoCharSymbol[0] : ' ';
            char c1 = twoCharSymbol.Length > 1 && twoCharSymbol[1] >= 32 ? twoCharSymbol[1] : ' ';

            int idx = screenY * Width + screenX;
            _charBuffer[idx].UnicodeChar = c0;
            _charBuffer[idx].Attributes = attributes;

            _charBuffer[idx + 1].UnicodeChar = c1;
            _charBuffer[idx + 1].Attributes = attributes;
        }

        public void Render()
        {
            int backBufferIndex = 1 - _activeBufferIndex;
            IntPtr backBuffer = _buffers[backBufferIndex];

            SmallRect writeRegion = new SmallRect
            {
                Left = 0,
                Top = 0,
                Right = (short)(Width - 1),
                Bottom = (short)(Height - 1)
            };

            WriteConsoleOutputW(
                backBuffer,
                _charBuffer,
                new Coord((short)Width, (short)Height),
                new Coord(0, 0),
                ref writeRegion);

            SetConsoleActiveScreenBuffer(backBuffer);
            _activeBufferIndex = backBufferIndex;
        }

        public void Dispose()
        {
            for (int i = 0; i < 2; i++)
            {
                if (_buffers[i] != IntPtr.Zero)
                {
                    CloseHandle(_buffers[i]);
                    _buffers[i] = IntPtr.Zero;
                }
            }
        }
    }

    public class WorldMap
    {
        public const int MapSize = 300;
        public const int MinRoomSeparation = 6;   // 방과 방 사이 최소 이격 거리 (6칸 이상)
        public const int MaxRoomSeparation = 14;  // 방이 너무 멀리 흩어지지 않도록 제한하는 최대 이격 거리
        public const int MinTotalRooms = 15;      // 최소 방 개수 (15개 이상)
        public const int MaxRetryCount = 20;      // 실패 시 최대 재시작 횟수

        public TileType[,] Tiles { get; private set; } = new TileType[MapSize, MapSize];
        public bool[,] Explored { get; private set; } = new bool[MapSize, MapSize];
        public List<Room> Rooms { get; private set; } = new List<Room>();

        public (int X, int Y) PlayerStart { get; private set; }
        public (int X, int Y) StartExitDoor { get; private set; }
        public (int X, int Y) BossEntranceDoor { get; private set; }
        public Room? BossRoom { get; private set; }

        private readonly Random _rng = new Random();

        private static double CalcDistance(double dx, double dy)
        {
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public bool GenerateWithRetries(out int attemptsUsed)
        {
            for (int attempt = 1; attempt <= MaxRetryCount; attempt++)
            {
                attemptsUsed = attempt;
                if (TryGenerateSingleMap())
                {
                    return true;
                }
            }

            attemptsUsed = MaxRetryCount;
            return false;
        }

        private bool TryGenerateSingleMap()
        {
            Tiles = new TileType[MapSize, MapSize];
            Explored = new bool[MapSize, MapSize];
            Rooms.Clear();
            BossRoom = null;

            for (int y = 0; y < MapSize; y++)
            {
                for (int x = 0; x < MapSize; x++)
                {
                    Tiles[x, y] = TileType.Void;
                }
            }

            // 1. 시작 방 생성 (맵 중앙 부근, 5x5)
            int startW = 5, startH = 5;
            int startX = MapSize / 2 - startW / 2;
            int startY = MapSize / 2 - startH / 2;
            Room startRoom = new Room
            {
                Id = 0,
                X = startX,
                Y = startY,
                Width = startW,
                Height = startH,
                Type = RoomType.Start,
                EventTriggered = true
            };
            PlaceRoom(startRoom);
            PlayerStart = (startRoom.CenterX, startRoom.CenterY);

            // 2. 일반 방 생성 (3x3 ~ 7x7, 최소 15개 이상, 6~14칸 이격 거리를 유지하며 밀집 배치)
            int targetRoomCount = _rng.Next(18, 25);
            int placementTries = 0;
            int maxPlacementTries = 8000;

            while (Rooms.Count < targetRoomCount && placementTries < maxPlacementTries)
            {
                placementTries++;
                int w = _rng.Next(3, 8);
                int h = _rng.Next(3, 8);

                // 기존 방 중 하나를 기준으로 가까운 위치(6~14칸 이격)에 새 방 후보 생성
                Room anchor = Rooms[_rng.Next(Rooms.Count)];
                int gap = _rng.Next(MinRoomSeparation, MaxRoomSeparation + 1);
                double angle = _rng.NextDouble() * Math.PI * 2.0;

                int offsetX = (int)Math.Round(Math.Cos(angle) * (gap + (anchor.Width + w) / 2.0));
                int offsetY = (int)Math.Round(Math.Sin(angle) * (gap + (anchor.Height + h) / 2.0));

                int x = anchor.CenterX + offsetX - w / 2;
                int y = anchor.CenterY + offsetY - h / 2;

                if (x < 6 || y < 6 || x + w >= MapSize - 6 || y + h >= MapSize - 6)
                    continue;

                Room candidate = new Room
                {
                    Id = Rooms.Count,
                    X = x,
                    Y = y,
                    Width = w,
                    Height = h,
                    Type = PickRandomRoomType()
                };

                if (CanPlaceRoom(candidate, enforceProximity: true))
                {
                    PlaceRoom(candidate);
                }
            }

            if (Rooms.Count < MinTotalRooms - 1)
            {
                return false;
            }

            // 3. 보스 방 생성 (15x15 크기, 기존 방들과 6~14칸 거리 유지하면서 시작점에서 가장 먼 외곽 배치)
            if (!PlaceBossRoom())
            {
                return false;
            }

            if (Rooms.Count < MinTotalRooms || BossRoom == null)
            {
                return false;
            }

            // 4. 최소 신장 트리(MST)로 가까운 방끼리 통로 연결
            ConnectRoomsWithMST();

            // 5. 시작 방 출구 및 보스 방 입구 지정
            if (!AssignStartAndBossDoors())
            {
                return false;
            }

            // 6. 시작 방 출구 -> 보스 방 입구 경로 연결 및 검증 (BFS)
            if (!EnsureAndVerifyBossPath())
            {
                return false;
            }

            // 7. 각 방 내부에 이벤트 오브젝트 배치
            PopulateRoomEvents();

            return true;
        }

        private RoomType PickRandomRoomType()
        {
            int roll = _rng.Next(100);
            if (roll < 35) return RoomType.Monster;
            if (roll < 55) return RoomType.Trap;
            if (roll < 75) return RoomType.Heal;
            if (roll < 92) return RoomType.Treasure;
            return RoomType.Normal;
        }

        private bool CanPlaceRoom(Room candidate, bool enforceProximity)
        {
            bool hasNearbyRoom = Rooms.Count == 0;

            foreach (var existing in Rooms)
            {
                int gapX = Math.Max(0, Math.Max(candidate.X - (existing.Right + 1), existing.X - (candidate.Right + 1)));
                int gapY = Math.Max(0, Math.Max(candidate.Y - (existing.Bottom + 1), existing.Y - (candidate.Bottom + 1)));
                int separation = Math.Max(gapX, gapY);

                // 최소 이격 거리(6칸) 미만이면 배치 불가
                if (separation < MinRoomSeparation)
                {
                    return false;
                }

                // 인접한 방이 최대 이격 거리 이내에 최소 1개 이상 있어야 멀리 흩어지지 않음
                if (separation <= MaxRoomSeparation)
                {
                    hasNearbyRoom = true;
                }
            }

            return !enforceProximity || hasNearbyRoom;
        }

        private void PlaceRoom(Room room)
        {
            Rooms.Add(room);

            for (int y = room.Y - 1; y <= room.Bottom + 1; y++)
            {
                for (int x = room.X - 1; x <= room.Right + 1; x++)
                {
                    if (x < 0 || y < 0 || x >= MapSize || y >= MapSize) continue;

                    bool isBorder = (x == room.X - 1 || x == room.Right + 1 || y == room.Y - 1 || y == room.Bottom + 1);
                    Tiles[x, y] = isBorder ? TileType.Wall : TileType.Floor;
                }
            }
        }

        private bool PlaceBossRoom()
        {
            int w = 15, h = 15;
            Room start = Rooms[0];
            Room? bestCandidate = null;
            double maxDist = -1;

            // 기존 방들 주변(6~14칸 거리)의 후보 위치를 탐색하여 시작점에서 가장 먼 외곽에 보스방 배치
            foreach (var anchor in Rooms)
            {
                for (int step = 0; step < 36; step++)
                {
                    double angle = (Math.PI * 2.0 / 36.0) * step;
                    int gap = _rng.Next(MinRoomSeparation, MaxRoomSeparation + 1);

                    int offsetX = (int)Math.Round(Math.Cos(angle) * (gap + (anchor.Width + w) / 2.0));
                    int offsetY = (int)Math.Round(Math.Sin(angle) * (gap + (anchor.Height + h) / 2.0));

                    int x = anchor.CenterX + offsetX - w / 2;
                    int y = anchor.CenterY + offsetY - h / 2;

                    if (x < 6 || y < 6 || x + w >= MapSize - 6 || y + h >= MapSize - 6)
                        continue;

                    Room candidate = new Room
                    {
                        Id = Rooms.Count,
                        X = x,
                        Y = y,
                        Width = w,
                        Height = h,
                        Type = RoomType.Boss
                    };

                    if (CanPlaceRoom(candidate, enforceProximity: true))
                    {
                        double dist = CalcDistance(candidate.CenterX - start.CenterX, candidate.CenterY - start.CenterY);
                        if (dist > maxDist)
                        {
                            maxDist = dist;
                            bestCandidate = candidate;
                        }
                    }
                }
            }

            if (bestCandidate != null)
            {
                PlaceRoom(bestCandidate);
                BossRoom = bestCandidate;
                return true;
            }

            return false;
        }

        private void ConnectRoomsWithMST()
        {
            HashSet<int> connected = new HashSet<int> { 0 };
            while (connected.Count < Rooms.Count)
            {
                Room? bestFrom = null;
                Room? bestTo = null;
                double bestDist = double.MaxValue;

                foreach (int fromId in connected)
                {
                    Room rA = Rooms[fromId];
                    foreach (var rB in Rooms)
                    {
                        if (connected.Contains(rB.Id)) continue;
                        double d = CalcDistance(rA.CenterX - rB.CenterX, rA.CenterY - rB.CenterY);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            bestFrom = rA;
                            bestTo = rB;
                        }
                    }
                }

                if (bestFrom != null && bestTo != null)
                {
                    CarveCorridor(bestFrom.CenterX, bestFrom.CenterY, bestTo.CenterX, bestTo.CenterY);
                    connected.Add(bestTo.Id);
                }
                else
                {
                    break;
                }
            }
        }

        private void CarveCorridor(int x1, int y1, int x2, int y2)
        {
            int curX = x1;
            int curY = y1;

            bool horizontalFirst = _rng.Next(2) == 0;
            if (horizontalFirst)
            {
                while (curX != x2)
                {
                    CarveCorridorCell(curX, curY);
                    curX += Math.Sign(x2 - curX);
                }
                while (curY != y2)
                {
                    CarveCorridorCell(curX, curY);
                    curY += Math.Sign(y2 - curY);
                }
            }
            else
            {
                while (curY != y2)
                {
                    CarveCorridorCell(curX, curY);
                    curY += Math.Sign(y2 - curY);
                }
                while (curX != x2)
                {
                    CarveCorridorCell(curX, curY);
                    curX += Math.Sign(x2 - curX);
                }
            }
            CarveCorridorCell(x2, y2);
        }

        private void CarveCorridorCell(int x, int y)
        {
            if (x <= 1 || y <= 1 || x >= MapSize - 2 || y >= MapSize - 2) return;

            if (Tiles[x, y] == TileType.Void || Tiles[x, y] == TileType.Wall)
            {
                Tiles[x, y] = TileType.Corridor;
            }

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = x + dx;
                    int ny = y + dy;
                    if (Tiles[nx, ny] == TileType.Void)
                    {
                        Tiles[nx, ny] = TileType.Wall;
                    }
                }
            }
        }

        private bool AssignStartAndBossDoors()
        {
            if (BossRoom == null) return false;

            Room start = Rooms[0];
            var startDoor = FindBestWallDoor(start, BossRoom.CenterX, BossRoom.CenterY);
            var bossDoor = FindBestWallDoor(BossRoom, start.CenterX, start.CenterY);

            if (startDoor == null || bossDoor == null) return false;

            StartExitDoor = startDoor.Value;
            BossEntranceDoor = bossDoor.Value;

            Tiles[StartExitDoor.X, StartExitDoor.Y] = TileType.Door;
            Tiles[BossEntranceDoor.X, BossEntranceDoor.Y] = TileType.Door;

            return true;
        }

        private (int X, int Y)? FindBestWallDoor(Room room, int targetX, int targetY)
        {
            (int X, int Y)? bestDoor = null;
            double bestScore = double.MaxValue;

            for (int x = room.X; x <= room.Right; x++)
            {
                TryEvaluateDoorCandidate(x, room.Y - 1, 0, -1, targetX, targetY, ref bestDoor, ref bestScore);
                TryEvaluateDoorCandidate(x, room.Bottom + 1, 0, 1, targetX, targetY, ref bestDoor, ref bestScore);
            }

            for (int y = room.Y; y <= room.Bottom; y++)
            {
                TryEvaluateDoorCandidate(room.X - 1, y, -1, 0, targetX, targetY, ref bestDoor, ref bestScore);
                TryEvaluateDoorCandidate(room.Right + 1, y, 1, 0, targetX, targetY, ref bestDoor, ref bestScore);
            }

            return bestDoor;
        }

        private void TryEvaluateDoorCandidate(
            int wx, int wy, int outDx, int outDy, int targetX, int targetY,
            ref (int X, int Y)? bestDoor, ref double bestScore)
        {
            int ox = wx + outDx;
            int oy = wy + outDy;
            if (ox <= 1 || oy <= 1 || ox >= MapSize - 2 || oy >= MapSize - 2) return;

            bool alreadyConnected = Tiles[wx, wy] == TileType.Corridor || Tiles[ox, oy] == TileType.Corridor;
            double dist = CalcDistance(wx - targetX, wy - targetY);
            double score = alreadyConnected ? dist - 1000.0 : dist;

            if (score < bestScore)
            {
                bestScore = score;
                bestDoor = (wx, wy);
            }
        }

        private bool EnsureAndVerifyBossPath()
        {
            if (!IsReachable(StartExitDoor, BossEntranceDoor))
            {
                CarveCorridor(StartExitDoor.X, StartExitDoor.Y, BossEntranceDoor.X, BossEntranceDoor.Y);
                Tiles[StartExitDoor.X, StartExitDoor.Y] = TileType.Door;
                Tiles[BossEntranceDoor.X, BossEntranceDoor.Y] = TileType.Door;
            }

            return IsReachable(StartExitDoor, BossEntranceDoor);
        }

        private bool IsReachable((int X, int Y) start, (int X, int Y) goal)
        {
            bool[,] visited = new bool[MapSize, MapSize];
            Queue<(int X, int Y)> queue = new Queue<(int X, int Y)>();

            queue.Enqueue(start);
            visited[start.X, start.Y] = true;

            int[] dx = { 0, 0, -1, 1 };
            int[] dy = { -1, 1, 0, 0 };

            while (queue.Count > 0)
            {
                var cur = queue.Dequeue();
                if (cur.X == goal.X && cur.Y == goal.Y)
                {
                    return true;
                }

                for (int i = 0; i < 4; i++)
                {
                    int nx = cur.X + dx[i];
                    int ny = cur.Y + dy[i];

                    if (nx < 0 || ny < 0 || nx >= MapSize || ny >= MapSize) continue;
                    if (visited[nx, ny]) continue;

                    TileType t = Tiles[nx, ny];
                    if (t != TileType.Void && t != TileType.Wall)
                    {
                        visited[nx, ny] = true;
                        queue.Enqueue((nx, ny));
                    }
                }
            }

            return false;
        }

        private void PopulateRoomEvents()
        {
            foreach (var room in Rooms)
            {
                int cx = room.CenterX;
                int cy = room.CenterY;

                switch (room.Type)
                {
                    case RoomType.Monster:
                        Tiles[cx, cy] = TileType.Monster;
                        break;
                    case RoomType.Trap:
                        Tiles[cx, cy] = TileType.Trap;
                        break;
                    case RoomType.Heal:
                        Tiles[cx, cy] = TileType.Heal;
                        break;
                    case RoomType.Treasure:
                        Tiles[cx, cy] = TileType.Treasure;
                        break;
                    case RoomType.Boss:
                        Tiles[cx, cy] = TileType.Boss;
                        break;
                }
            }
        }

        public void RevealAround(int px, int py, int radius = 7)
        {
            for (int y = py - radius; y <= py + radius; y++)
            {
                for (int x = px - radius; x <= px + radius; x++)
                {
                    if (x >= 0 && y >= 0 && x < MapSize && y < MapSize)
                    {
                        if (CalcDistance(x - px, y - py) <= radius)
                        {
                            Explored[x, y] = true;
                        }
                    }
                }
            }
        }
    }

    public class Game
    {
        private const int ViewTilesW = 35;  // 뷰포트 가로 타일 수 (화면 폭 70칸 사용)
        private const int ViewTilesH = 30;  // 뷰포트 세로 타일 수 (화면 높이 30줄 사용)
        private const int ScreenWidth = 116; // 맵(70칸) + 우측 UI 패널(46칸)
        private const int ScreenHeight = 32;

        private WorldMap _world = new WorldMap();
        private int _playerX;
        private int _playerY;
        private int _hp = 100;
        private int _maxHp = 100;
        private int _atk = 15;
        private int _gold = 0;
        private int _generationAttempts = 0;
        private bool _isGameOver = false;
        private bool _isVictory = false;
        private string _statusMessage = "탐험을 시작합니다! 보스(BB)를 처치하세요.";

        public void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;

            if (!_world.GenerateWithRetries(out _generationAttempts))
            {
                Console.Clear();
                Console.WriteLine($"[생성 취소] 최대 재시작 횟수({WorldMap.MaxRetryCount}회)를 초과하여 맵 생성을 취소했습니다.");
                Console.WriteLine("아무 키나 누르면 종료합니다...");
                Console.ReadKey(true);
                return;
            }

            _playerX = _world.PlayerStart.X;
            _playerY = _world.PlayerStart.Y;
            _world.RevealAround(_playerX, _playerY);

            using var buffer = new ConsoleDoubleBuffer(ScreenWidth, ScreenHeight);

            while (true)
            {
                RenderFrame(buffer);

                var keyInfo = Console.ReadKey(true);
                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    break;
                }

                if (_isGameOver || _isVictory)
                {
                    if (keyInfo.Key == ConsoleKey.R)
                    {
                        RestartGame();
                    }
                    continue;
                }

                int dx = 0, dy = 0;
                switch (keyInfo.Key)
                {
                    case ConsoleKey.W:
                    case ConsoleKey.UpArrow:
                        dy = -1;
                        break;
                    case ConsoleKey.S:
                    case ConsoleKey.DownArrow:
                        dy = 1;
                        break;
                    case ConsoleKey.A:
                    case ConsoleKey.LeftArrow:
                        dx = -1;
                        break;
                    case ConsoleKey.D:
                    case ConsoleKey.RightArrow:
                        dx = 1;
                        break;
                    case ConsoleKey.R:
                        RestartGame();
                        continue;
                }

                if (dx != 0 || dy != 0)
                {
                    TryMovePlayer(dx, dy);
                }
            }
        }

        private void RestartGame()
        {
            if (!_world.GenerateWithRetries(out _generationAttempts))
            {
                _statusMessage = $"맵 생성 실패 ({WorldMap.MaxRetryCount}회 재시도 초과).";
                return;
            }

            _playerX = _world.PlayerStart.X;
            _playerY = _world.PlayerStart.Y;
            _hp = 100;
            _maxHp = 100;
            _atk = 15;
            _gold = 0;
            _isGameOver = false;
            _isVictory = false;
            _statusMessage = $"새 월드 생성 완료! (시도 횟수: {_generationAttempts}회)";
            _world.RevealAround(_playerX, _playerY);
        }

        private void TryMovePlayer(int dx, int dy)
        {
            int nx = _playerX + dx;
            int ny = _playerY + dy;

            if (nx < 0 || ny < 0 || nx >= WorldMap.MapSize || ny >= WorldMap.MapSize)
                return;

            TileType targetTile = _world.Tiles[nx, ny];
            if (targetTile == TileType.Void || targetTile == TileType.Wall)
            {
                _statusMessage = "벽으로 막혀 있습니다.";
                return;
            }

            _playerX = nx;
            _playerY = ny;
            _world.RevealAround(_playerX, _playerY);

            HandleTileEvent(nx, ny, targetTile);
        }

        private void HandleTileEvent(int x, int y, TileType tile)
        {
            switch (tile)
            {
                case TileType.Door:
                    if ((x, y) == _world.StartExitDoor)
                        _statusMessage = "시작 방 출구(Door)를 통과했습니다.";
                    else if ((x, y) == _world.BossEntranceDoor)
                        _statusMessage = "경고! 보스 방 입구(Door)에 진입했습니다!";
                    break;

                case TileType.Monster:
                    int dmg = Math.Max(5, 22 - _atk / 3);
                    _hp -= dmg;
                    _gold += 15;
                    _world.Tiles[x, y] = TileType.Floor;
                    if (_hp <= 0)
                    {
                        _hp = 0;
                        _isGameOver = true;
                        _statusMessage = "몬스터에게 패배했습니다! [R] 재시작 / [ESC] 종료";
                    }
                    else
                    {
                        _statusMessage = $"몬스터 처치! HP -{dmg}, 골드 +15 획득.";
                    }
                    break;

                case TileType.Trap:
                    int trapDmg = 15;
                    _hp -= trapDmg;
                    _world.Tiles[x, y] = TileType.Floor;
                    if (_hp <= 0)
                    {
                        _hp = 0;
                        _isGameOver = true;
                        _statusMessage = "함정에 빠져 쓰러졌습니다! [R] 재시작";
                    }
                    else
                    {
                        _statusMessage = $"함정 발동! 가시에 찔려 HP -{trapDmg} 감소.";
                    }
                    break;

                case TileType.Heal:
                    int healAmount = 30;
                    _hp = Math.Min(_maxHp, _hp + healAmount);
                    _world.Tiles[x, y] = TileType.Floor;
                    _statusMessage = $"회복의 샘 발견! HP +{healAmount} 회복.";
                    break;

                case TileType.Treasure:
                    _atk += 5;
                    _gold += 50;
                    _world.Tiles[x, y] = TileType.Floor;
                    _statusMessage = "보물 상자 개봉! 공격력 +5, 골드 +50 획득.";
                    break;

                case TileType.Boss:
                    int bossHp = 120;
                    int turns = (int)Math.Ceiling((double)bossHp / _atk);
                    int totalBossDmg = Math.Max(10, (turns - 1) * 14);
                    _hp -= totalBossDmg;
                    if (_hp <= 0)
                    {
                        _hp = 0;
                        _isGameOver = true;
                        _statusMessage = "보스에게 패배했습니다... [R] 재시작";
                    }
                    else
                    {
                        _world.Tiles[x, y] = TileType.Floor;
                        _isVictory = true;
                        _statusMessage = "보스 처치 성공! 미로 정복 완료! [R] 새 게임";
                    }
                    break;
            }
        }

        private void RenderFrame(ConsoleDoubleBuffer buffer)
        {
            buffer.Clear(0x07);

            // 카메라 좌상단 좌표 계산 (플레이어 중심 추적 및 300x300 맵 경계 클램핑)
            int camX = Math.Clamp(_playerX - ViewTilesW / 2, 0, WorldMap.MapSize - ViewTilesW);
            int camY = Math.Clamp(_playerY - ViewTilesH / 2, 0, WorldMap.MapSize - ViewTilesH);

            // 타일맵 렌더링 (가로 2 : 세로 1 비율 보정)
            for (int vy = 0; vy < ViewTilesH; vy++)
            {
                for (int vx = 0; vx < ViewTilesW; vx++)
                {
                    int wx = camX + vx;
                    int wy = camY + vy;

                    if (wx == _playerX && wy == _playerY)
                    {
                        buffer.DrawTile2x1(vx, vy, "@@", 0x0E); // 밝은 노랑 플레이어
                        continue;
                    }

                    if (!_world.Explored[wx, wy])
                    {
                        buffer.DrawTile2x1(vx, vy, "  ", 0x00);
                        continue;
                    }

                    TileType tile = _world.Tiles[wx, wy];
                    var (symbol, color) = GetTileVisual(tile);
                    buffer.DrawTile2x1(vx, vy, symbol, color);
                }
            }

            // 우측 상태 및 범례 패널 렌더링 (화면 폭 116칸에 맞춰 한글 2셀 단위 폭으로 여유 있게 배치)
            int uiX = ViewTilesW * 2 + 2; // X = 72
            buffer.DrawString(uiX, 1, "=== 300x300 미로 로그라이크 ===", 0x0B);
            buffer.DrawString(uiX, 3, $"플레이어 위치 : ({_playerX}, {_playerY})", 0x0F);
            buffer.DrawString(uiX, 4, $"보스 방 입구  : ({_world.BossEntranceDoor.X}, {_world.BossEntranceDoor.Y})", 0x0D);
            buffer.DrawString(uiX, 5, $"생성된 방 수  : {_world.Rooms.Count}개 (시도 {_generationAttempts}회)", 0x07);

            buffer.DrawString(uiX, 7, $"체력 (HP)     : {_hp} / {_maxHp}", _hp <= 30 ? (short)0x0C : (short)0x0A);
            buffer.DrawString(uiX, 8, $"공격력 (ATK)  : {_atk}", 0x0E);
            buffer.DrawString(uiX, 9, $"보유 골드     : {_gold} G", 0x06);

            buffer.DrawString(uiX, 11, "--- 타일 범례 (2:1 비율) ---", 0x0B);
            buffer.DrawString(uiX, 12, "@@ : 플레이어", 0x0E);
            buffer.DrawString(uiX, 13, "## : 벽    .. : 바닥", 0x08);
            buffer.DrawString(uiX, 14, "++ : 통로  [] : 출입구 문", 0x07);
            buffer.DrawString(uiX, 15, "MM : 몬스터 전투", 0x0C);
            buffer.DrawString(uiX, 16, "^^ : 함정", 0x05);
            buffer.DrawString(uiX, 17, "HH : 체력 회복", 0x0A);
            buffer.DrawString(uiX, 18, "$$ : 보물 상자", 0x06);
            buffer.DrawString(uiX, 19, "BB : 보스 (15x15 보스방)", 0x0D);

            buffer.DrawString(uiX, 21, "--- 조작 안내 ---", 0x0B);
            buffer.DrawString(uiX, 22, "이동 : 방향키 / WASD", 0x07);
            buffer.DrawString(uiX, 23, "맵 재생성 : R  /  종료 : ESC", 0x07);

            // 하단 메시지 로그
            buffer.DrawString(0, ViewTilesH + 1, $"[상태] {_statusMessage}", 0x0F);

            buffer.Render();
        }

        private (string symbol, short color) GetTileVisual(TileType tile)
        {
            return tile switch
            {
                TileType.Void     => ("  ", 0x00),
                TileType.Wall     => ("##", 0x08),
                TileType.Floor    => ("..", 0x07),
                TileType.Corridor => ("++", 0x03),
                TileType.Door     => ("[]", 0x0B),
                TileType.Monster  => ("MM", 0x0C),
                TileType.Trap     => ("^^", 0x05),
                TileType.Heal     => ("HH", 0x0A),
                TileType.Treasure => ("$$", 0x0E),
                TileType.Boss     => ("BB", 0x0D),
                _                 => ("  ", 0x00)
            };
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            Game game = new Game();
            game.Run();
        }
    }
}
