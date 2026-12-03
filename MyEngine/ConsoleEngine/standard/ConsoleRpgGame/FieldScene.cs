using ConsoleEngine;

namespace ConsoleRpgGame;

public class FieldScene : Scene
{
    private readonly PlayerState _player;
    private readonly Random _rng = new();

    private const int MapWidth = 66;
    private const int MapHeight = 16;
    private readonly char[,] _map = new char[MapHeight, MapWidth];

    private int _px = 6;
    private int _py = 7;

    // 상점 입장 구역 좌표 ('S')
    private const int ShopX = 8;
    private const int ShopY = 3;

    private string _log = "Move to spots & press Interact, or step into [S] Shop!";

    public FieldScene(PlayerState player)
    {
        _player = player;
        InitMap();
    }

    private void InitMap()
    {
        for (int y = 0; y < MapHeight; y++)
        {
            for (int x = 0; x < MapWidth; x++)
            {
                if (y == 0 || y == MapHeight - 1 || x == 0 || x == MapWidth - 1)
                    _map[y, x] = '#';
                else
                    _map[y, x] = '.';
            }
        }

        // 상점 특정 공간 ('S')
        _map[ShopY, ShopX] = 'S';

        // 벌목 나무 ('T')
        _map[4, 22] = 'T';
        _map[5, 24] = 'T';
        _map[6, 21] = 'T';

        // 낚시터 연못 ('~')
        for (int y = 11; y <= 13; y++)
            for (int x = 14; x <= 22; x++)
                _map[y, x] = '~';

        // 일반 몬스터 사냥터 ('M')
        _map[4, 44] = 'M';
        _map[7, 48] = 'M';
        _map[11, 42] = 'M';

        // 보스 레이드 구역 ('B')
        _map[8, 58] = 'B';
    }

    public override void Input(ConsoleKey key)
    {
        if (key == KeyBindings.Get(GameAction.Pause))
        {
            PushScene(new PauseScene());
            return;
        }

        if (key == KeyBindings.Get(GameAction.Enhance))
        {
            PushScene(new EnhanceScene(_player));
            return;
        }

        if (key == ConsoleKey.H)
        {
            UsePotion();
            return;
        }

        int nx = _px;
        int ny = _py;

        if (key == KeyBindings.Get(GameAction.MoveUp) || key == ConsoleKey.UpArrow) ny--;
        else if (key == KeyBindings.Get(GameAction.MoveDown) || key == ConsoleKey.DownArrow) ny++;
        else if (key == KeyBindings.Get(GameAction.MoveLeft) || key == ConsoleKey.LeftArrow) nx--;
        else if (key == KeyBindings.Get(GameAction.MoveRight) || key == ConsoleKey.RightArrow) nx++;
        else if (key == KeyBindings.Get(GameAction.Interact))
        {
            InteractNearby();
            return;
        }

        if (nx != _px || ny != _py)
        {
            TryMove(nx, ny);
        }
    }

    private void TryMove(int nx, int ny)
    {
        if (nx < 1 || nx >= MapWidth - 1 || ny < 1 || ny >= MapHeight - 1) return;

        char tile = _map[ny, nx];
        if (tile == '#' || tile == '~' || tile == 'T' || tile == 'M' || tile == 'B')
        {
            _log = $"Blocked by '{tile}'. Press [{KeyBindings.Get(GameAction.Interact)}] next to it to interact!";
            return;
        }

        _px = nx;
        _py = ny;

        // 특정 공간(상점 좌표)에 들어가면 상점창 자동 오픈
        if (_px == ShopX && _py == ShopY)
        {
            _log = "Entered the Merchant Shop!";
            PushScene(new ShopScene(_player));
        }
    }

    private void InteractNearby()
    {
        int[] dx = { 0, 0, -1, 1, 0 };
        int[] dy = { -1, 1, 0, 0, 0 };

        for (int i = 0; i < 5; i++)
        {
            int tx = _px + dx[i];
            int ty = _py + dy[i];
            if (tx < 0 || tx >= MapWidth || ty < 0 || ty >= MapHeight) continue;

            char tile = _map[ty, tx];
            if (tile == 'S')
            {
                PushScene(new ShopScene(_player));
                return;
            }
            if (tile == 'T')
            {
                _player.Wood++;
                int bonusGold = _rng.Next(5, 16);
                _player.Gold += bonusGold;
                _log = $"Chopped Wood! (+1 Wood, +{bonusGold}G)";
                return;
            }
            if (tile == '~')
            {
                _player.Fish++;
                int bonusGold = _rng.Next(10, 26);
                _player.Gold += bonusGold;
                _log = $"Caught a Fish! (+1 Fish, +{bonusGold}G)";
                return;
            }
            if (tile == 'M')
            {
                HuntMonster();
                return;
            }
            if (tile == 'B')
            {
                RaidBoss();
                return;
            }
        }

        _log = "Nothing nearby to interact with.";
    }

    private void HuntMonster()
    {
        int damageTaken = Math.Max(2, 18 - (_player.TotalAttack / 3));
        _player.Hp -= damageTaken;

        if (_player.Hp <= 0)
        {
            _player.Hp = _player.MaxHp / 2;
            _player.Gold = Math.Max(0, _player.Gold - 30);
            _log = "Defeated by Monster! Lost 30G and revived at camp.";
            _px = 6;
            _py = 7;
            return;
        }

        int reward = _rng.Next(35, 70) + _player.TotalAttack;
        _player.Gold += reward;
        _log = $"Hunted Monster! (-{damageTaken} HP, +{reward}G)";
    }

    private void RaidBoss()
    {
        if (_player.TotalAttack < 25)
        {
            _log = $"Boss is too strong! Need ATK 25+ (Current: {_player.TotalAttack}). Enhance weapon!";
            return;
        }

        int damageTaken = Math.Max(5, 45 - (_player.TotalAttack / 2));
        _player.Hp -= damageTaken;

        if (_player.Hp <= 0)
        {
            _player.Hp = _player.MaxHp / 2;
            _player.Gold = Math.Max(0, _player.Gold - 100);
            _log = "Boss Raid Failed! Lost 100G and revived at camp.";
            _px = 6;
            _py = 7;
            return;
        }

        int reward = _rng.Next(250, 450) + (_player.TotalAttack * 3);
        _player.Gold += reward;
        _log = $"BOSS RAID CLEARED! (-{damageTaken} HP, +{reward}G!)";
    }

    private void UsePotion()
    {
        if (_player.Potions <= 0)
        {
            _log = "No HP Potions left!";
            return;
        }
        if (_player.Hp >= _player.MaxHp)
        {
            _log = "HP is already full!";
            return;
        }

        _player.Potions--;
        _player.Hp = Math.Min(_player.MaxHp, _player.Hp + 50);
        _log = $"Used HP Potion! Restored 50 HP. (Left: {_player.Potions})";
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        // 상단 상태바
        string weaponName = _player.EquippedWeapon?.DisplayName ?? "None";
        screen.DrawText(2, 0, $"GOLD:{_player.Gold}G | HP:{_player.Hp}/{_player.MaxHp} | ATK:{_player.TotalAttack} | WPN:{weaponName}");
        screen.DrawText(2, 1, $"BAG -> Potions:{_player.Potions} | Charms:{_player.LuckCharms} | Scrolls:{_player.SafeScrolls} | Wood:{_player.Wood} | Fish:{_player.Fish}");

        // 필드 맵 출력
        int offsetX = 2;
        int offsetY = 3;
        for (int y = 0; y < MapHeight; y++)
        {
            for (int x = 0; x < MapWidth; x++)
            {
                screen.Draw(offsetX + x, offsetY + y, _map[y, x]);
            }
        }

        // 플레이어 '@'
        screen.Draw(offsetX + _px, offsetY + _py, '@');

        // 범례 및 하단 안내
        screen.DrawText(2, offsetY + MapHeight + 1, "LEGEND: [@]You  [S]Shop  [T]Tree  [~]Fish  [M]Monster  [B]Boss");
        screen.DrawText(2, offsetY + MapHeight + 2, $"LOG: {_log}");
        screen.DrawText(2, offsetY + MapHeight + 3,
            $"[{KeyBindings.Get(GameAction.Interact)}]Interact  [{KeyBindings.Get(GameAction.Enhance)}]Enhance  [H]Potion  [{KeyBindings.Get(GameAction.Pause)}]Pause");
    }
}
