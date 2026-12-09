using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;

namespace CsTopDownTactical
{
    // =========================================================================
    // 1. JSON DATA MODELS
    // =========================================================================
    public class GameData
    {
        [JsonPropertyName("gameConfig")] public GameConfig GameConfig { get; set; } = new();
        [JsonPropertyName("difficultyModules")] public Dictionary<string, DifficultyModule> DifficultyModules { get; set; } = new();
        [JsonPropertyName("armory")] public Armory Armory { get; set; } = new();
        [JsonPropertyName("enemyArchetypes")] public List<EnemyArchetype> EnemyArchetypes { get; set; } = new();
        [JsonPropertyName("rounds")] public List<RoundConfig> Rounds { get; set; } = new();
        [JsonPropertyName("physicsSAT")] public PhysicsSatConfig PhysicsSat { get; set; } = new();
    }

    public class GameConfig
    {
        [JsonPropertyName("title")] public string Title { get; set; } = "CS: TOP-DOWN TACTICAL";
        [JsonPropertyName("version")] public string Version { get; set; } = "1.0.0";
        [JsonPropertyName("startingCash")] public int StartingCash { get; set; } = 800;
        [JsonPropertyName("maxCash")] public int MaxCash { get; set; } = 16000;
        [JsonPropertyName("playerDefaults")] public PlayerDefaults PlayerDefaults { get; set; } = new();
        [JsonPropertyName("controls")] public ControlsConfig Controls { get; set; } = new();
    }

    public class PlayerDefaults
    {
        [JsonPropertyName("hp")] public int Hp { get; set; } = 100;
        [JsonPropertyName("armor")] public int Armor { get; set; } = 0;
        [JsonPropertyName("moveSpeed")] public float MoveSpeed { get; set; } = 220f;
        [JsonPropertyName("colliderRadius")] public float ColliderRadius { get; set; } = 16f;
        [JsonPropertyName("defaultWeaponId")] public string DefaultWeaponId { get; set; } = "usp_s";
    }

    public class ControlsConfig
    {
        [JsonPropertyName("moveUp")] public string MoveUp { get; set; } = "W";
        [JsonPropertyName("moveDown")] public string MoveDown { get; set; } = "S";
        [JsonPropertyName("moveLeft")] public string MoveLeft { get; set; } = "A";
        [JsonPropertyName("moveRight")] public string MoveRight { get; set; } = "D";
        [JsonPropertyName("reload")] public string Reload { get; set; } = "R";
        [JsonPropertyName("fire")] public string Fire { get; set; } = "MouseLeft";
        [JsonPropertyName("buyMenu")] public string BuyMenu { get; set; } = "B";
    }

    public class DifficultyModule
    {
        [JsonPropertyName("label")] public string Label { get; set; } = "NORMAL";
        [JsonPropertyName("enemyHpMultiplier")] public float EnemyHpMultiplier { get; set; } = 1.0f;
        [JsonPropertyName("enemyDamageMultiplier")] public float EnemyDamageMultiplier { get; set; } = 1.0f;
        [JsonPropertyName("aiReactionTimeMs")] public float AiReactionTimeMs { get; set; } = 400f;
        [JsonPropertyName("aiAccuracy")] public float AiAccuracy { get; set; } = 0.75f;
        [JsonPropertyName("rewardMultiplier")] public float RewardMultiplier { get; set; } = 1.0f;
    }

    public class Armory
    {
        [JsonPropertyName("equipment")] public List<EquipmentItem> Equipment { get; set; } = new();
        [JsonPropertyName("weapons")] public List<WeaponItem> Weapons { get; set; } = new();
    }

    public class EquipmentItem
    {
        [JsonPropertyName("id")] public string Id { get; set; } = "";
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("type")] public string Type { get; set; } = "";
        [JsonPropertyName("price")] public int Price { get; set; }
        [JsonPropertyName("armorValue")] public int ArmorValue { get; set; }
        [JsonPropertyName("damageReduction")] public float DamageReduction { get; set; }
    }

    public class WeaponItem
    {
        [JsonPropertyName("id")] public string Id { get; set; } = "";
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("category")] public string Category { get; set; } = "";
        [JsonPropertyName("price")] public int Price { get; set; }
        [JsonPropertyName("isDefault")] public bool IsDefault { get; set; }
        [JsonPropertyName("damage")] public float Damage { get; set; }
        [JsonPropertyName("fireRateMs")] public float FireRateMs { get; set; }
        [JsonPropertyName("magazineSize")] public int MagazineSize { get; set; }
        [JsonPropertyName("reloadTimeMs")] public float ReloadTimeMs { get; set; }
        [JsonPropertyName("bulletSpeed")] public float BulletSpeed { get; set; }
        [JsonPropertyName("spreadAngle")] public float SpreadAngle { get; set; }
        [JsonPropertyName("killReward")] public int KillReward { get; set; }
        [JsonPropertyName("tacticalJuice")] public TacticalJuice TacticalJuice { get; set; } = new();
    }

    public class TacticalJuice
    {
        [JsonPropertyName("screenShake")] public float ScreenShake { get; set; }
        [JsonPropertyName("muzzleFlashScale")] public float MuzzleFlashScale { get; set; }
        [JsonPropertyName("shellEject")] public bool ShellEject { get; set; }
        [JsonPropertyName("silenced")] public bool Silenced { get; set; }
    }

    public class EnemyArchetype
    {
        [JsonPropertyName("id")] public string Id { get; set; } = "";
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("baseHp")] public float BaseHp { get; set; }
        [JsonPropertyName("baseArmor")] public float BaseArmor { get; set; }
        [JsonPropertyName("moveSpeed")] public float MoveSpeed { get; set; }
        [JsonPropertyName("weaponId")] public string WeaponId { get; set; } = "";
        [JsonPropertyName("sightRange")] public float SightRange { get; set; }
        [JsonPropertyName("patrolSpeedRatio")] public float PatrolSpeedRatio { get; set; }
    }

    public class RoundConfig
    {
        [JsonPropertyName("roundNumber")] public int RoundNumber { get; set; }
        [JsonPropertyName("enemiesCount")] public int EnemiesCount { get; set; }
        [JsonPropertyName("enemyPool")] public List<string> EnemyPool { get; set; } = new();
        [JsonPropertyName("roundWinBonus")] public int RoundWinBonus { get; set; }
        [JsonPropertyName("roundLossBonus")] public int RoundLossBonus { get; set; }
    }

    public class PhysicsSatConfig
    {
        [JsonPropertyName("collisionLayers")] public Dictionary<string, int> CollisionLayers { get; set; } = new();
        [JsonPropertyName("resolutionIterations")] public int ResolutionIterations { get; set; } = 4;
        [JsonPropertyName("pushOutEpsilon")] public float PushOutEpsilon { get; set; } = 0.01f;
    }

    // =========================================================================
    // 2. SAT COLLISION ENGINE (Circle vs AABB & Circle vs Circle)
    // =========================================================================
    public struct AabbWall
    {
        public float MinX, MinY, MaxX, MaxY;
        public AabbWall(float x, float y, float w, float h)
        {
            MinX = x; MinY = y; MaxX = x + w; MaxY = y + h;
        }
    }

    public static class SatPhysics
    {
        public static bool ResolveCircleAabb(ref Vector2 pos, float radius, AabbWall box, float epsilon)
        {
            float closestX = Math.Clamp(pos.X, box.MinX, box.MaxX);
            float closestY = Math.Clamp(pos.Y, box.MinY, box.MaxY);

            float dx = pos.X - closestX;
            float dy = pos.Y - closestY;
            float distSq = dx * dx + dy * dy;

            if (distSq >= radius * radius) return false;

            float dist = MathF.Sqrt(distSq);
            if (dist > 0.0001f)
            {
                float penetration = (radius - dist) + epsilon;
                pos.X += (dx / dist) * penetration;
                pos.Y += (dy / dist) * penetration;
            }
            else
            {
                // Center is inside box; push out along minimum penetration axis
                float leftPen = pos.X - box.MinX;
                float rightPen = box.MaxX - pos.X;
                float topPen = pos.Y - box.MinY;
                float bottomPen = box.MaxY - pos.Y;

                float minPen = Math.Min(Math.Min(leftPen, rightPen), Math.Min(topPen, bottomPen));
                if (minPen == leftPen) pos.X = box.MinX - radius - epsilon;
                else if (minPen == rightPen) pos.X = box.MaxX + radius + epsilon;
                else if (minPen == topPen) pos.Y = box.MinY - radius - epsilon;
                else pos.Y = box.MaxY + radius + epsilon;
            }
            return true;
        }

        public static bool CircleIntersectsAabb(Vector2 pos, float radius, AabbWall box)
        {
            float closestX = Math.Clamp(pos.X, box.MinX, box.MaxX);
            float closestY = Math.Clamp(pos.Y, box.MinY, box.MaxY);
            float dx = pos.X - closestX;
            float dy = pos.Y - closestY;
            return (dx * dx + dy * dy) <= radius * radius;
        }
    }

    // =========================================================================
    // 3. DOUBLE-BUFFERED CONSOLE RENDERER (2:1 Aspect Ratio Correction)
    // =========================================================================
    public class ConsoleDoubleBuffer
    {
        public int LogicalWidth { get; }
        public int LogicalHeight { get; }
        public int BufferWidth => LogicalWidth * 2;
        public int BufferHeight => LogicalHeight;

        private readonly char[,] _backChars;
        private readonly ConsoleColor[,] _backFg;
        private readonly ConsoleColor[,] _backBg;

        private readonly char[,] _frontChars;
        private readonly ConsoleColor[,] _frontFg;
        private readonly ConsoleColor[,] _frontBg;

        private bool _firstFrame = true;

        public ConsoleDoubleBuffer(int logicalWidth, int logicalHeight)
        {
            LogicalWidth = logicalWidth;
            LogicalHeight = logicalHeight;

            _backChars = new char[BufferHeight, BufferWidth];
            _backFg = new ConsoleColor[BufferHeight, BufferWidth];
            _backBg = new ConsoleColor[BufferHeight, BufferWidth];

            _frontChars = new char[BufferHeight, BufferWidth];
            _frontFg = new ConsoleColor[BufferHeight, BufferWidth];
            _frontBg = new ConsoleColor[BufferHeight, BufferWidth];

            Clear(ConsoleColor.Black);
        }

        public void Clear(ConsoleColor bg = ConsoleColor.Black)
        {
            for (int y = 0; y < BufferHeight; y++)
            {
                for (int x = 0; x < BufferWidth; x++)
                {
                    _backChars[y, x] = ' ';
                    _backFg[y, x] = ConsoleColor.Gray;
                    _backBg[y, x] = bg;
                }
            }
        }

        // Draws a 1:1 square logical cell using 2 horizontal characters (2:1 aspect correction)
        public void SetLogicalCell(int lx, int ly, char leftChar, char rightChar, ConsoleColor fg, ConsoleColor bg = ConsoleColor.Black)
        {
            if (lx < 0 || lx >= LogicalWidth || ly < 0 || ly >= LogicalHeight) return;
            int bx = lx * 2;
            _backChars[ly, bx] = leftChar;
            _backFg[ly, bx] = fg;
            _backBg[ly, bx] = bg;

            _backChars[ly, bx + 1] = rightChar;
            _backFg[ly, bx + 1] = fg;
            _backBg[ly, bx + 1] = bg;
        }

        public void WriteText(int bx, int by, string text, ConsoleColor fg, ConsoleColor bg = ConsoleColor.Black)
        {
            if (by < 0 || by >= BufferHeight) return;
            for (int i = 0; i < text.Length; i++)
            {
                int x = bx + i;
                if (x < 0 || x >= BufferWidth) break;
                _backChars[by, x] = text[i];
                _backFg[by, x] = fg;
                _backBg[by, x] = bg;
            }
        }

        public void DrawBox(int bx, int by, int w, int h, ConsoleColor borderFg, ConsoleColor fillBg = ConsoleColor.Black)
        {
            for (int y = by; y < by + h; y++)
            {
                for (int x = bx; x < bx + w; x++)
                {
                    if (x < 0 || x >= BufferWidth || y < 0 || y >= BufferHeight) continue;
                    bool isTop = y == by;
                    bool isBottom = y == by + h - 1;
                    bool isLeft = x == bx;
                    bool isRight = x == bx + w - 1;

                    char c = ' ';
                    if (isTop && isLeft) c = '+';
                    else if (isTop && isRight) c = '+';
                    else if (isBottom && isLeft) c = '+';
                    else if (isBottom && isRight) c = '+';
                    else if (isTop || isBottom) c = '-';
                    else if (isLeft || isRight) c = '|';

                    _backChars[y, x] = c;
                    _backFg[y, x] = borderFg;
                    _backBg[y, x] = fillBg;
                }
            }
        }

        public void Present()
        {
            Console.CursorVisible = false;
            var sb = new StringBuilder();

            for (int y = 0; y < BufferHeight; y++)
            {
                bool rowDirty = _firstFrame;
                if (!rowDirty)
                {
                    for (int x = 0; x < BufferWidth; x++)
                    {
                        if (_backChars[y, x] != _frontChars[y, x] ||
                            _backFg[y, x] != _frontFg[y, x] ||
                            _backBg[y, x] != _frontBg[y, x])
                        {
                            rowDirty = true;
                            break;
                        }
                    }
                }

                if (!rowDirty) continue;

                try
                {
                    Console.SetCursorPosition(0, y);
                }
                catch
                {
                    return;
                }

                int runStart = 0;
                while (runStart < BufferWidth)
                {
                    ConsoleColor fg = _backFg[y, runStart];
                    ConsoleColor bg = _backBg[y, runStart];
                    sb.Clear();

                    int x = runStart;
                    while (x < BufferWidth && _backFg[y, x] == fg && _backBg[y, x] == bg)
                    {
                        sb.Append(_backChars[y, x]);
                        _frontChars[y, x] = _backChars[y, x];
                        _frontFg[y, x] = fg;
                        _frontBg[y, x] = bg;
                        x++;
                    }

                    Console.ForegroundColor = fg;
                    Console.BackgroundColor = bg;
                    Console.Write(sb.ToString());
                    runStart = x;
                }
            }

            _firstFrame = false;
            Console.ResetColor();
        }

        public void ForceFullRedraw()
        {
            _firstFrame = true;
        }
    }

    // =========================================================================
    // 4. GAME ENTITIES & STATE
    // =========================================================================
    public enum GameState
    {
        MENU,
        BUY,
        PLAY,
        WON,
        GAMEOVER
    }

    public class PlayerEntity
    {
        public Vector2 Position;
        public Vector2 AimDirection = new(1, 0);
        public float Hp;
        public float Armor;
        public int Cash;
        public int Eliminations;
        public WeaponItem EquippedWeapon = new();
        public int CurrentAmmo;
        public bool IsReloading;
        public float ReloadTimerMs;
        public float FireCooldownMs;
    }

    public class EnemyEntity
    {
        public EnemyArchetype Archetype = new();
        public WeaponItem Weapon = new();
        public Vector2 Position;
        public Vector2 PatrolDir;
        public float Hp;
        public float Armor;
        public float ReactionTimerMs;
        public float FireCooldownMs;
        public bool PlayerSpotted;
    }

    public class Projectile
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Damage;
        public bool IsPlayerOwned;
        public int KillReward;
        public float LifeTimeSec = 2.0f;
    }

    public class ShellParticle
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float LifeTimeSec = 0.5f;
    }

    // =========================================================================
    // 5. MAIN GAME ENGINE
    // =========================================================================
    public class TacticalGame
    {
        private readonly GameData _data;
        private readonly ConsoleDoubleBuffer _renderer;
        private readonly Random _rng = new();

        private GameState _state = GameState.MENU;
        private string _selectedDifficulty = "NORMAL";
        private int _currentRoundIndex = 0;

        // Logical Map Size (1:1 world units: 60 x 34 -> rendered as 120 x 34 console cells with 2:1 aspect fix)
        private const int MapCols = 60;
        private const int MapRows = 34;
        private const float CellSize = 20.0f;

        private readonly List<AabbWall> _walls = new();
        private readonly PlayerEntity _player = new();
        private readonly List<EnemyEntity> _enemies = new();
        private readonly List<Projectile> _projectiles = new();
        private readonly List<ShellParticle> _shells = new();

        private float _screenShakeTimer = 0f;
        private float _screenShakeIntensity = 0f;
        private float _muzzleFlashTimer = 0f;
        private string _statusBanner = "";
        private float _statusBannerTimer = 0f;

        public TacticalGame(GameData data)
        {
            _data = data;
            _renderer = new ConsoleDoubleBuffer(MapCols, MapRows);
            BuildMap();
            ResetCampaign();
        }

        private void BuildMap()
        {
            _walls.Clear();
            float w = MapCols * CellSize;
            float h = MapRows * CellSize;

            // Outer boundary walls
            _walls.Add(new AabbWall(0, 0, w, CellSize));
            _walls.Add(new AabbWall(0, h - CellSize, w, CellSize));
            _walls.Add(new AabbWall(0, 0, CellSize, h));
            _walls.Add(new AabbWall(w - CellSize, 0, CellSize, h));

            // Tactical cover blocks
            _walls.Add(new AabbWall(12 * CellSize, 7 * CellSize, 5 * CellSize, 4 * CellSize));
            _walls.Add(new AabbWall(43 * CellSize, 7 * CellSize, 5 * CellSize, 4 * CellSize));
            _walls.Add(new AabbWall(27 * CellSize, 14 * CellSize, 6 * CellSize, 6 * CellSize));
            _walls.Add(new AabbWall(12 * CellSize, 23 * CellSize, 5 * CellSize, 4 * CellSize));
            _walls.Add(new AabbWall(43 * CellSize, 23 * CellSize, 5 * CellSize, 4 * CellSize));
        }

        private void ResetCampaign()
        {
            _currentRoundIndex = 0;
            _player.Cash = _data.GameConfig.StartingCash;
            _player.Hp = _data.GameConfig.PlayerDefaults.Hp;
            _player.Armor = _data.GameConfig.PlayerDefaults.Armor;
            _player.Eliminations = 0;

            var defaultWep = _data.Armory.Weapons.FirstOrDefault(w => w.Id == _data.GameConfig.PlayerDefaults.DefaultWeaponId)
                             ?? _data.Armory.Weapons.First();
            EquipWeapon(defaultWep);
        }

        private void EquipWeapon(WeaponItem weapon)
        {
            _player.EquippedWeapon = weapon;
            _player.CurrentAmmo = weapon.MagazineSize;
            _player.IsReloading = false;
            _player.ReloadTimerMs = 0f;
            _player.FireCooldownMs = 0f;
        }

        private void StartRound()
        {
            _projectiles.Clear();
            _shells.Clear();
            _enemies.Clear();

            _player.Position = new Vector2(5 * CellSize, (MapRows / 2f) * CellSize);
            _player.AimDirection = new Vector2(1, 0);
            _player.CurrentAmmo = _player.EquippedWeapon.MagazineSize;
            _player.IsReloading = false;

            var roundCfg = _data.Rounds[Math.Clamp(_currentRoundIndex, 0, _data.Rounds.Count - 1)];
            var diff = _data.DifficultyModules[_selectedDifficulty];

            for (int i = 0; i < roundCfg.EnemiesCount; i++)
            {
                string archId = roundCfg.EnemyPool[_rng.Next(roundCfg.EnemyPool.Count)];
                var arch = _data.EnemyArchetypes.First(a => a.Id == archId);
                var wep = _data.Armory.Weapons.First(w => w.Id == arch.WeaponId);

                Vector2 spawnPos;
                int safety = 0;
                do
                {
                    float sx = _rng.Next(25, MapCols - 4) * CellSize;
                    float sy = _rng.Next(3, MapRows - 3) * CellSize;
                    spawnPos = new Vector2(sx, sy);
                    safety++;
                } while (safety < 50 && _walls.Any(wall => SatPhysics.CircleIntersectsAabb(spawnPos, 20f, wall)));

                float angle = (float)(_rng.NextDouble() * Math.PI * 2);
                _enemies.Add(new EnemyEntity
                {
                    Archetype = arch,
                    Weapon = wep,
                    Position = spawnPos,
                    PatrolDir = new Vector2(MathF.Cos(angle), MathF.Sin(angle)),
                    Hp = arch.BaseHp * diff.EnemyHpMultiplier,
                    Armor = arch.BaseArmor,
                    ReactionTimerMs = diff.AiReactionTimeMs,
                    FireCooldownMs = 200f
                });
            }

            _state = GameState.PLAY;
            _renderer.ForceFullRedraw();
        }

        public void Run()
        {
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    Console.SetWindowSize(Math.Min(Console.LargestWindowWidth, _renderer.BufferWidth + 2),
                                          Math.Min(Console.LargestWindowHeight, _renderer.BufferHeight + 2));
                    Console.SetBufferSize(_renderer.BufferWidth + 2, _renderer.BufferHeight + 2);
                }
            }
            catch { /* Ignore resize restrictions on non-Windows terminals */ }

            Console.Clear();
            var sw = Stopwatch.StartNew();
            double lastTime = sw.Elapsed.TotalSeconds;

            while (true)
            {
                double now = sw.Elapsed.TotalSeconds;
                float dt = (float)(now - lastTime);
                lastTime = now;
                dt = Math.Clamp(dt, 0.001f, 0.1f);

                if (!HandleInput(dt)) break;
                Update(dt);
                Render();

                Thread.Sleep(16);
            }

            Console.ResetColor();
            Console.Clear();
            Console.WriteLine("Thank you for playing CS: TOP-DOWN TACTICAL!");
        }

        private bool HandleInput(float dt)
        {
            while (Console.KeyAvailable)
            {
                var keyInfo = Console.ReadKey(true);
                var key = keyInfo.Key;

                if (key == ConsoleKey.Escape) return false;

                if (_state == GameState.MENU)
                {
                    if (key == ConsoleKey.D1 || key == ConsoleKey.LeftArrow)
                        CycleDifficulty(-1);
                    else if (key == ConsoleKey.D2 || key == ConsoleKey.RightArrow)
                        CycleDifficulty(1);
                    else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar)
                    {
                        ResetCampaign();
                        StartRound();
                    }
                }
                else if (_state == GameState.BUY)
                {
                    if (key == ConsoleKey.D0 || key == ConsoleKey.K)
                    {
                        var kevlar = _data.Armory.Equipment.First();
                        if (_player.Cash >= kevlar.Price && _player.Armor < kevlar.ArmorValue)
                        {
                            _player.Cash -= kevlar.Price;
                            _player.Armor = kevlar.ArmorValue;
                            SetBanner($"Purchased {kevlar.Name} (+100 ARMOR)");
                        }
                    }
                    else if (key >= ConsoleKey.D1 && key <= ConsoleKey.D5)
                    {
                        int idx = key - ConsoleKey.D1;
                        if (idx < _data.Armory.Weapons.Count)
                        {
                            var wep = _data.Armory.Weapons[idx];
                            if (_player.EquippedWeapon.Id != wep.Id && _player.Cash >= wep.Price)
                            {
                                _player.Cash -= wep.Price;
                                EquipWeapon(wep);
                                SetBanner($"Equipped {wep.Name}!");
                            }
                        }
                    }
                    else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar || key == ConsoleKey.B)
                    {
                        StartRound();
                    }
                }
                else if (_state == GameState.PLAY)
                {
                    Vector2 move = Vector2.Zero;
                    if (key == ConsoleKey.W) move.Y -= 1;
                    if (key == ConsoleKey.S) move.Y += 1;
                    if (key == ConsoleKey.A) move.X -= 1;
                    if (key == ConsoleKey.D) move.X += 1;

                    if (move != Vector2.Zero)
                    {
                        move = Vector2.Normalize(move);
                        _player.AimDirection = move;
                        _player.Position += move * _data.GameConfig.PlayerDefaults.MoveSpeed * 0.08f;
                        ResolveEntityWalls(ref _player.Position, _data.GameConfig.PlayerDefaults.ColliderRadius);
                    }

                    Vector2 aim = Vector2.Zero;
                    if (key == ConsoleKey.UpArrow) aim.Y -= 1;
                    if (key == ConsoleKey.DownArrow) aim.Y += 1;
                    if (key == ConsoleKey.LeftArrow) aim.X -= 1;
                    if (key == ConsoleKey.RightArrow) aim.X += 1;
                    if (aim != Vector2.Zero)
                    {
                        _player.AimDirection = Vector2.Normalize(aim);
                    }

                    if (key == ConsoleKey.R && !_player.IsReloading && _player.CurrentAmmo < _player.EquippedWeapon.MagazineSize)
                    {
                        _player.IsReloading = true;
                        _player.ReloadTimerMs = _player.EquippedWeapon.ReloadTimeMs;
                    }

                    if (key == ConsoleKey.Spacebar || key == ConsoleKey.F || key == ConsoleKey.Enter)
                    {
                        TryPlayerFire();
                    }

                    if (key == ConsoleKey.B)
                    {
                        _state = GameState.BUY;
                        _renderer.ForceFullRedraw();
                    }
                }
                else if (_state == GameState.WON)
                {
                    if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar)
                    {
                        _currentRoundIndex++;
                        if (_currentRoundIndex >= _data.Rounds.Count)
                        {
                            _currentRoundIndex = _data.Rounds.Count - 1;
                        }
                        _state = GameState.BUY;
                        _renderer.ForceFullRedraw();
                    }
                }
                else if (_state == GameState.GAMEOVER)
                {
                    if (key == ConsoleKey.Enter || key == ConsoleKey.R)
                    {
                        _state = GameState.MENU;
                        _renderer.ForceFullRedraw();
                    }
                }
            }
            return true;
        }

        private void CycleDifficulty(int delta)
        {
            var keys = _data.DifficultyModules.Keys.ToList();
            int idx = keys.IndexOf(_selectedDifficulty);
            idx = (idx + delta + keys.Count) % keys.Count;
            _selectedDifficulty = keys[idx];
        }

        private void SetBanner(string text)
        {
            _statusBanner = text;
            _statusBannerTimer = 2.0f;
        }

        private void TryPlayerFire()
        {
            var wep = _player.EquippedWeapon;
            if (_player.IsReloading || _player.FireCooldownMs > 0f) return;

            if (_player.CurrentAmmo <= 0)
            {
                _player.IsReloading = true;
                _player.ReloadTimerMs = wep.ReloadTimeMs;
                return;
            }

            _player.CurrentAmmo--;
            _player.FireCooldownMs = wep.FireRateMs;

            _screenShakeTimer = 0.12f;
            _screenShakeIntensity = wep.TacticalJuice.ScreenShake * 0.25f;
            _muzzleFlashTimer = 0.06f;

            if (wep.TacticalJuice.ShellEject)
            {
                Vector2 perp = new(-_player.AimDirection.Y, _player.AimDirection.X);
                _shells.Add(new ShellParticle
                {
                    Position = _player.Position,
                    Velocity = perp * 60f + new Vector2((float)(_rng.NextDouble() - 0.5) * 30f, (float)(_rng.NextDouble() - 0.5) * 30f)
                });
            }

            float spreadRad = (wep.SpreadAngle * (MathF.PI / 180f)) * (float)(_rng.NextDouble() - 0.5);
            Vector2 dir = RotateVector(_player.AimDirection, spreadRad);

            _projectiles.Add(new Projectile
            {
                Position = _player.Position + dir * 18f,
                Velocity = dir * wep.BulletSpeed,
                Damage = wep.Damage,
                IsPlayerOwned = true,
                KillReward = wep.KillReward
            });

            if (_player.CurrentAmmo == 0)
            {
                _player.IsReloading = true;
                _player.ReloadTimerMs = wep.ReloadTimeMs;
            }
        }

        private void Update(float dt)
        {
            if (_statusBannerTimer > 0f) _statusBannerTimer -= dt;
            if (_screenShakeTimer > 0f) _screenShakeTimer -= dt;
            if (_muzzleFlashTimer > 0f) _muzzleFlashTimer -= dt;

            if (_state != GameState.PLAY) return;

            float dtMs = dt * 1000f;
            if (_player.FireCooldownMs > 0f) _player.FireCooldownMs -= dtMs;

            if (_player.IsReloading)
            {
                _player.ReloadTimerMs -= dtMs;
                if (_player.ReloadTimerMs <= 0f)
                {
                    _player.IsReloading = false;
                    _player.CurrentAmmo = _player.EquippedWeapon.MagazineSize;
                }
            }

            for (int i = _shells.Count - 1; i >= 0; i--)
            {
                _shells[i].Position += _shells[i].Velocity * dt;
                _shells[i].Velocity *= 0.9f;
                _shells[i].LifeTimeSec -= dt;
                if (_shells[i].LifeTimeSec <= 0f) _shells.RemoveAt(i);
            }

            var diff = _data.DifficultyModules[_selectedDifficulty];
            foreach (var enemy in _enemies)
            {
                if (enemy.FireCooldownMs > 0f) enemy.FireCooldownMs -= dtMs;

                Vector2 toPlayer = _player.Position - enemy.Position;
                float dist = toPlayer.Length();

                if (dist <= enemy.Archetype.SightRange && HasLineOfSight(enemy.Position, _player.Position))
                {
                    enemy.PlayerSpotted = true;
                    enemy.ReactionTimerMs -= dtMs;

                    if (dist > 140f)
                    {
                        Vector2 chaseDir = Vector2.Normalize(toPlayer);
                        enemy.Position += chaseDir * enemy.Archetype.MoveSpeed * dt;
                        ResolveEntityWalls(ref enemy.Position, 16f);
                    }

                    if (enemy.ReactionTimerMs <= 0f && enemy.FireCooldownMs <= 0f)
                    {
                        enemy.FireCooldownMs = enemy.Weapon.FireRateMs * 1.4f;
                        Vector2 aimDir = Vector2.Normalize(toPlayer);
                        float inaccuracy = (1f - diff.AiAccuracy) * 0.35f * (float)(_rng.NextDouble() - 0.5);
                        aimDir = RotateVector(aimDir, inaccuracy);

                        _projectiles.Add(new Projectile
                        {
                            Position = enemy.Position + aimDir * 18f,
                            Velocity = aimDir * enemy.Weapon.BulletSpeed * 0.75f,
                            Damage = enemy.Weapon.Damage * diff.EnemyDamageMultiplier * 0.55f,
                            IsPlayerOwned = false
                        });
                    }
                }
                else
                {
                    enemy.PlayerSpotted = false;
                    enemy.ReactionTimerMs = diff.AiReactionTimeMs;
                    enemy.Position += enemy.PatrolDir * (enemy.Archetype.MoveSpeed * enemy.Archetype.PatrolSpeedRatio) * dt;
                    if (ResolveEntityWalls(ref enemy.Position, 16f))
                    {
                        enemy.PatrolDir = -enemy.PatrolDir;
                    }
                }
            }

            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                var p = _projectiles[i];
                p.Position += p.Velocity * dt;
                p.LifeTimeSec -= dt;

                if (p.LifeTimeSec <= 0f || _walls.Any(w => SatPhysics.CircleIntersectsAabb(p.Position, 4f, w)))
                {
                    _projectiles.RemoveAt(i);
                    continue;
                }

                if (p.IsPlayerOwned)
                {
                    bool hitEnemy = false;
                    for (int eIdx = _enemies.Count - 1; eIdx >= 0; eIdx--)
                    {
                        var enemy = _enemies[eIdx];
                        if (Vector2.Distance(p.Position, enemy.Position) <= 18f)
                        {
                            ApplyDamage(ref enemy.Hp, ref enemy.Armor, p.Damage);
                            hitEnemy = true;

                            if (enemy.Hp <= 0f)
                            {
                                _player.Eliminations++;
                                int reward = (int)(p.KillReward * diff.RewardMultiplier);
                                _player.Cash = Math.Min(_data.GameConfig.MaxCash, _player.Cash + reward);
                                _enemies.RemoveAt(eIdx);
                            }
                            break;
                        }
                    }

                    if (hitEnemy)
                    {
                        _projectiles.RemoveAt(i);
                    }
                }
                else
                {
                    if (Vector2.Distance(p.Position, _player.Position) <= _data.GameConfig.PlayerDefaults.ColliderRadius)
                    {
                        ApplyDamage(ref _player.Hp, ref _player.Armor, p.Damage);
                        _projectiles.RemoveAt(i);

                        if (_player.Hp <= 0f)
                        {
                            _player.Hp = 0;
                            var roundCfg = _data.Rounds[Math.Clamp(_currentRoundIndex, 0, _data.Rounds.Count - 1)];
                            _player.Cash = Math.Min(_data.GameConfig.MaxCash, _player.Cash + roundCfg.RoundLossBonus);
                            _state = GameState.GAMEOVER;
                            _renderer.ForceFullRedraw();
                            return;
                        }
                    }
                }
            }

            if (_enemies.Count == 0)
            {
                var roundCfg = _data.Rounds[Math.Clamp(_currentRoundIndex, 0, _data.Rounds.Count - 1)];
                int winBonus = (int)(roundCfg.RoundWinBonus * diff.RewardMultiplier);
                _player.Cash = Math.Min(_data.GameConfig.MaxCash, _player.Cash + winBonus);
                _state = GameState.WON;
                _renderer.ForceFullRedraw();
            }
        }

        private void ApplyDamage(ref float hp, ref float armor, float rawDamage)
        {
            float reduction = _data.Armory.Equipment.First().DamageReduction;
            if (armor > 0f)
            {
                float absorbed = rawDamage * reduction;
                float armorLoss = Math.Min(armor, absorbed);
                armor -= armorLoss;
                hp -= (rawDamage - armorLoss * 0.5f);
            }
            else
            {
                hp -= rawDamage;
            }
        }

        private bool ResolveEntityWalls(ref Vector2 pos, float radius)
        {
            bool collided = false;
            int iterations = _data.PhysicsSat.ResolutionIterations;
            float eps = _data.PhysicsSat.PushOutEpsilon;

            for (int iter = 0; iter < iterations; iter++)
            {
                foreach (var wall in _walls)
                {
                    if (SatPhysics.ResolveCircleAabb(ref pos, radius, wall, eps))
                    {
                        collided = true;
                    }
                }
            }
            return collided;
        }

        private bool HasLineOfSight(Vector2 start, Vector2 end)
        {
            Vector2 diff = end - start;
            float dist = diff.Length();
            int steps = (int)(dist / 10f);
            Vector2 step = diff / Math.Max(1, steps);

            Vector2 curr = start;
            for (int i = 0; i < steps; i++)
            {
                curr += step;
                if (_walls.Any(w => SatPhysics.CircleIntersectsAabb(curr, 2f, w))) return false;
            }
            return true;
        }

        private static Vector2 RotateVector(Vector2 v, float radians)
        {
            float cos = MathF.Cos(radians);
            float sin = MathF.Sin(radians);
            return new Vector2(v.X * cos - v.Y * sin, v.X * sin + v.Y * cos);
        }

        // =====================================================================
        // 6. UI SCREEN RENDERERS
        // =====================================================================
        private void Render()
        {
            _renderer.Clear(ConsoleColor.Black);

            switch (_state)
            {
                case GameState.MENU:
                    RenderMenu();
                    break;
                case GameState.BUY:
                    RenderBuyMenu();
                    break;
                case GameState.PLAY:
                    RenderGameplayAndHud();
                    break;
                case GameState.WON:
                    RenderRoundWon();
                    break;
                case GameState.GAMEOVER:
                    RenderGameOver();
                    break;
            }

            _renderer.Present();
        }

        private void RenderMenu()
        {
            int w = _renderer.BufferWidth;
            int h = _renderer.BufferHeight;
            _renderer.DrawBox(10, 3, w - 20, h - 6, ConsoleColor.DarkCyan);

            string title = _data.GameConfig.Title;
            _renderer.WriteText((w - title.Length) / 2, 6, title, ConsoleColor.Yellow);

            string sub = "SAT Collision Physics  *  Tactical Juice  *  2:1 Aspect Corrected  *  Double Buffered";
            _renderer.WriteText((w - sub.Length) / 2, 8, sub, ConsoleColor.Cyan);

            _renderer.WriteText((w - 28) / 2, 12, "[ SELECT DIFFICULTY MODULE ]", ConsoleColor.White);

            int startX = (w - 42) / 2;
            foreach (var kvp in _data.DifficultyModules)
            {
                bool active = kvp.Key == _selectedDifficulty;
                string label = active ? $"> [{kvp.Key}] <" : $"  {kvp.Key}  ";
                _renderer.WriteText(startX, 14, label, active ? ConsoleColor.Black : ConsoleColor.Gray,
                                    active ? ConsoleColor.Green : ConsoleColor.Black);
                startX += 15;
            }

            var d = _data.DifficultyModules[_selectedDifficulty];
            string diffStats = $"Enemy HP: x{d.EnemyHpMultiplier:0.00} | DMG: x{d.EnemyDamageMultiplier:0.00} | AI React: {d.AiReactionTimeMs}ms | Reward: x{d.RewardMultiplier:0.00}";
            _renderer.WriteText((w - diffStats.Length) / 2, 17, diffStats, ConsoleColor.DarkYellow);

            string startPrompt = ">>> PRESS [ENTER] OR [SPACE] FOR MISSION START <<<";
            _renderer.WriteText((w - startPrompt.Length) / 2, 21, startPrompt, ConsoleColor.Green);

            var c = _data.GameConfig.Controls;
            string controls = $"{c.MoveUp}{c.MoveLeft}{c.MoveDown}{c.MoveRight}: Move | Arrows: Aim | Space/F: Fire | {c.Reload}: Reload | {c.BuyMenu}: Armory | ESC: Quit";
            _renderer.WriteText((w - controls.Length) / 2, 26, controls, ConsoleColor.DarkGray);
        }

        private void RenderBuyMenu()
        {
            int w = _renderer.BufferWidth;
            int h = _renderer.BufferHeight;
            var roundCfg = _data.Rounds[Math.Clamp(_currentRoundIndex, 0, _data.Rounds.Count - 1)];

            _renderer.DrawBox(4, 2, w - 8, h - 4, ConsoleColor.Yellow);
            _renderer.WriteText(8, 4, "BUY MENU (TACTICAL ARMORY)", ConsoleColor.Yellow);

            string cashText = $"ROUND {roundCfg.RoundNumber} PREPARATION CASH: $ {_player.Cash:N0}";
            _renderer.WriteText(w - cashText.Length - 8, 4, cashText, ConsoleColor.Green);

            _renderer.WriteText(8, 7, "[ EQUIPMENT ]", ConsoleColor.Cyan);
            var kevlar = _data.Armory.Equipment.First();
            bool hasFullArmor = _player.Armor >= kevlar.ArmorValue;
            bool canAffordArmor = _player.Cash >= kevlar.Price && !hasFullArmor;
            string armorLine = $"[0] {kevlar.Name,-16} | +{kevlar.ArmorValue} ARMOR (50% DMG Reduction) | $ {kevlar.Price:N0} " +
                               (hasFullArmor ? "[EQUIPPED]" : canAffordArmor ? "[AVAILABLE]" : "[INSUFFICIENT FUNDS]");
            _renderer.WriteText(8, 9, armorLine, hasFullArmor ? ConsoleColor.DarkGreen : (canAffordArmor ? ConsoleColor.White : ConsoleColor.DarkGray));

            _renderer.WriteText(8, 12, "[ WEAPONS CATALOG ]", ConsoleColor.Cyan);
            for (int i = 0; i < _data.Armory.Weapons.Count; i++)
            {
                var wep = _data.Armory.Weapons[i];
                bool equipped = _player.EquippedWeapon.Id == wep.Id;
                bool canAfford = _player.Cash >= wep.Price;
                string status = equipped ? "[EQUIPPED]" : (canAfford ? "[BUY]" : "[INSUFFICIENT FUNDS]");
                ConsoleColor color = equipped ? ConsoleColor.Green : (canAfford ? ConsoleColor.White : ConsoleColor.DarkGray);

                string line = $"[{i + 1}] {wep.Name,-14} ({wep.Category.ToUpper(),-6}) | DMG: {wep.Damage,2} | MAG: {wep.MagazineSize,2} | $ {wep.Price,5:N0}  {status}";
                _renderer.WriteText(8, 14 + i * 2, line, color);
            }

            if (_statusBannerTimer > 0f)
            {
                _renderer.WriteText((w - _statusBanner.Length) / 2, h - 7, _statusBanner, ConsoleColor.Cyan);
            }

            string deploy = ">>> PRESS [ENTER] OR [SPACE] TO DEPLOY TO ROUND <<<";
            _renderer.WriteText((w - deploy.Length) / 2, h - 5, deploy, ConsoleColor.Black, ConsoleColor.Green);
        }

        private void RenderGameplayAndHud()
        {
            int shakeX = 0, shakeY = 0;
            if (_screenShakeTimer > 0f)
            {
                shakeX = _rng.Next(-(int)Math.Ceiling(_screenShakeIntensity), (int)Math.Ceiling(_screenShakeIntensity) + 1);
                shakeY = _rng.Next(-(int)Math.Ceiling(_screenShakeIntensity), (int)Math.Ceiling(_screenShakeIntensity) + 1);
            }

            foreach (var wall in _walls)
            {
                int startCol = (int)(wall.MinX / CellSize);
                int endCol = (int)(wall.MaxX / CellSize);
                int startRow = (int)(wall.MinY / CellSize);
                int endRow = (int)(wall.MaxY / CellSize);

                for (int r = startRow; r < endRow; r++)
                {
                    for (int c = startCol; c < endCol; c++)
                    {
                        _renderer.SetLogicalCell(c + shakeX, r + shakeY, '#', '#', ConsoleColor.DarkGray, ConsoleColor.Gray);
                    }
                }
            }

            foreach (var s in _shells)
            {
                int lx = (int)(s.Position.X / CellSize) + shakeX;
                int ly = (int)(s.Position.Y / CellSize) + shakeY;
                _renderer.SetLogicalCell(lx, ly, '.', ' ', ConsoleColor.DarkYellow);
            }

            foreach (var p in _projectiles)
            {
                int lx = (int)(p.Position.X / CellSize) + shakeX;
                int ly = (int)(p.Position.Y / CellSize) + shakeY;
                ConsoleColor col = p.IsPlayerOwned ? ConsoleColor.Yellow : ConsoleColor.Red;
                _renderer.SetLogicalCell(lx, ly, '*', '*', col);
            }

            foreach (var e in _enemies)
            {
                int lx = (int)(e.Position.X / CellSize) + shakeX;
                int ly = (int)(e.Position.Y / CellSize) + shakeY;
                char tag = e.Archetype.Id == "heavy" ? 'H' : (e.Archetype.Id == "rusher" ? 'R' : 'T');
                _renderer.SetLogicalCell(lx, ly, '[', tag, e.PlayerSpotted ? ConsoleColor.Red : ConsoleColor.DarkRed);
            }

            int px = (int)(_player.Position.X / CellSize) + shakeX;
            int py = (int)(_player.Position.Y / CellSize) + shakeY;
            _renderer.SetLogicalCell(px, py, '@', '>', ConsoleColor.Cyan);

            int aimX = (int)((_player.Position.X + _player.AimDirection.X * CellSize * 1.4f) / CellSize) + shakeX;
            int aimY = (int)((_player.Position.Y + _player.AimDirection.Y * CellSize * 1.4f) / CellSize) + shakeY;
            if (_muzzleFlashTimer > 0f)
            {
                _renderer.SetLogicalCell(aimX, aimY, 'X', '+', ConsoleColor.Yellow);
            }
            else
            {
                _renderer.SetLogicalCell(aimX, aimY, '+', ' ', ConsoleColor.Green);
            }

            var roundCfg = _data.Rounds[Math.Clamp(_currentRoundIndex, 0, _data.Rounds.Count - 1)];
            string topLeft = $" ROUND {roundCfg.RoundNumber} ({_selectedDifficulty}) | ENEMIES: {_enemies.Count} ";
            _renderer.WriteText(2, 0, topLeft, ConsoleColor.White, ConsoleColor.DarkBlue);

            string topRight = $" $ {_player.Cash:N0} ";
            _renderer.WriteText(_renderer.BufferWidth - topRight.Length - 2, 0, topRight, ConsoleColor.Green, ConsoleColor.Black);

            int bottomRow = _renderer.BufferHeight - 1;
            ConsoleColor hpColor = _player.Hp <= 25 ? ConsoleColor.Red : ConsoleColor.Green;
            string bottomLeft = $" HP: {(int)Math.Ceiling(_player.Hp)} | ARMOR: {(int)_player.Armor} ";
            _renderer.WriteText(2, bottomRow, bottomLeft, hpColor, ConsoleColor.Black);

            string reloadAlert = _player.IsReloading ? " [RELOADING...]" : "";
            ConsoleColor ammoColor = _player.CurrentAmmo <= 3 ? ConsoleColor.Red : ConsoleColor.Yellow;
            string bottomRight = $" {_player.EquippedWeapon.Name} | {_player.CurrentAmmo} / {_player.EquippedWeapon.MagazineSize}{reloadAlert} ";
            _renderer.WriteText(_renderer.BufferWidth - bottomRight.Length - 2, bottomRow, bottomRight, ammoColor, ConsoleColor.Black);
        }

        private void RenderRoundWon()
        {
            int w = _renderer.BufferWidth;
            int h = _renderer.BufferHeight;
            var roundCfg = _data.Rounds[Math.Clamp(_currentRoundIndex, 0, _data.Rounds.Count - 1)];
            var diff = _data.DifficultyModules[_selectedDifficulty];
            int winBonus = (int)(roundCfg.RoundWinBonus * diff.RewardMultiplier);

            _renderer.DrawBox(18, 6, w - 36, h - 12, ConsoleColor.Green);
            string header = "=== ROUND WON ===";
            _renderer.WriteText((w - header.Length) / 2, 9, header, ConsoleColor.Green);

            string elims = $"Eliminations: {_player.Eliminations}";
            string bonus = $"Round Bonus: +$ {winBonus:N0}";
            string total = $"Total Balance: $ {_player.Cash:N0}";

            _renderer.WriteText((w - elims.Length) / 2, 13, elims, ConsoleColor.White);
            _renderer.WriteText((w - bonus.Length) / 2, 15, bonus, ConsoleColor.Cyan);
            _renderer.WriteText((w - total.Length) / 2, 17, total, ConsoleColor.Yellow);

            string nextBtn = ">>> PRESS [ENTER] TO PROCEED TO ARMORY <<<";
            _renderer.WriteText((w - nextBtn.Length) / 2, 22, nextBtn, ConsoleColor.Black, ConsoleColor.Green);
        }

        private void RenderGameOver()
        {
            int w = _renderer.BufferWidth;
            int h = _renderer.BufferHeight;
            _renderer.DrawBox(18, 6, w - 36, h - 12, ConsoleColor.Red);

            string header = "=== MISSION FAILED (KIA) ===";
            _renderer.WriteText((w - header.Length) / 2, 10, header, ConsoleColor.Red);

            string stats = $"Total Eliminations: {_player.Eliminations} | Cash Remaining: $ {_player.Cash:N0}";
            _renderer.WriteText((w - stats.Length) / 2, 14, stats, ConsoleColor.White);

            string retry = ">>> PRESS [ENTER] TO RETURN TO MAIN MENU <<<";
            _renderer.WriteText((w - retry.Length) / 2, 20, retry, ConsoleColor.Yellow);
        }
    }

    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string jsonPath = Path.Combine(AppContext.BaseDirectory, "cs-topdown-game-data.json");
            if (!File.Exists(jsonPath))
            {
                jsonPath = "cs-topdown-game-data.json";
            }

            if (!File.Exists(jsonPath))
            {
                Console.WriteLine("Error: cs-topdown-game-data.json not found!");
                return;
            }

            string jsonText = File.ReadAllText(jsonPath, Encoding.UTF8);
            var gameData = JsonSerializer.Deserialize<GameData>(jsonText) ?? new GameData();

            var game = new TacticalGame(gameData);
            game.Run();
        }
    }
}
