using ConsoleEngine;

namespace ConsoleRpgGame;

public class EnhanceScene : Scene
{
    private readonly PlayerState _player;
    private readonly Random _rng = new();
    private int _selectedWeaponIndex = 0;
    private bool _useLuckCharm = false;
    private bool _useSafeScroll = false;
    private string _message = "Free enhance! Success: +1 | Fail: DESTROYED.";

    public EnhanceScene(PlayerState player)
    {
        _player = player;
    }

    private List<Weapon> GetAllWeapons()
    {
        var list = new List<Weapon>();
        if (_player.EquippedWeapon != null) list.Add(_player.EquippedWeapon);
        list.AddRange(_player.InventoryWeapons);
        return list;
    }

    private int GetSuccessRate(int level)
    {
        int baseRate = Math.Max(10, 90 - (level * 10));
        if (_useLuckCharm && _player.LuckCharms > 0)
        {
            baseRate = Math.Min(100, baseRate + 15);
        }
        return baseRate;
    }

    public override void Input(ConsoleKey key)
    {
        var weapons = GetAllWeapons();

        if (key == ConsoleKey.Escape || key == KeyBindings.Get(GameAction.Enhance))
        {
            PopScene();
            return;
        }

        if (weapons.Count == 0) return;

        if (key == ConsoleKey.UpArrow || key == KeyBindings.Get(GameAction.MoveUp))
        {
            _selectedWeaponIndex = (_selectedWeaponIndex - 1 + weapons.Count) % weapons.Count;
        }
        else if (key == ConsoleKey.DownArrow || key == KeyBindings.Get(GameAction.MoveDown))
        {
            _selectedWeaponIndex = (_selectedWeaponIndex + 1) % weapons.Count;
        }
        else if (key == ConsoleKey.D1)
        {
            if (_player.LuckCharms > 0) _useLuckCharm = !_useLuckCharm;
            else _message = "No Luck Charms available!";
        }
        else if (key == ConsoleKey.D2)
        {
            if (_player.SafeScrolls > 0) _useSafeScroll = !_useSafeScroll;
            else _message = "No Safe Scrolls available!";
        }
        else if (key == ConsoleKey.E && _selectedWeaponIndex > 0)
        {
            // 인벤토리 무기를 장착
            _player.Equip(weapons[_selectedWeaponIndex]);
            _selectedWeaponIndex = 0;
            _message = $"Equipped {_player.EquippedWeapon?.DisplayName}!";
        }
        else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar)
        {
            AttemptEnhance(weapons[_selectedWeaponIndex]);
        }
    }

    private void AttemptEnhance(Weapon target)
    {
        int rate = GetSuccessRate(target.Level);

        if (_useLuckCharm && _player.LuckCharms > 0)
        {
            _player.LuckCharms--;
            if (_player.LuckCharms == 0) _useLuckCharm = false;
        }

        bool usedScroll = false;
        if (_useSafeScroll && _player.SafeScrolls > 0)
        {
            _player.SafeScrolls--;
            usedScroll = true;
            if (_player.SafeScrolls == 0) _useSafeScroll = false;
        }

        int roll = _rng.Next(1, 101);
        if (roll <= rate)
        {
            target.Level++;
            _message = $"SUCCESS! {target.DisplayName} (Value: {target.SellPrice}G)";
        }
        else
        {
            if (usedScroll)
            {
                _message = $"FAILED! Safe Scroll protected {target.DisplayName}.";
            }
            else
            {
                string destroyedName = target.DisplayName;
                if (_player.EquippedWeapon == target) _player.EquippedWeapon = null;
                else _player.InventoryWeapons.Remove(target);

                _selectedWeaponIndex = 0;
                _message = $"BOOM! {destroyedName} was DESTROYED!";
            }
        }
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        UiHelper.DrawBox(screen, 4, 2, screen.Width - 8, screen.Height - 4, "BLACKSMITH FORGE (FREE ENHANCE)");

        var weapons = GetAllWeapons();
        if (weapons.Count == 0)
        {
            screen.DrawText(8, 6, "No weapons left! Buy a weapon at the Shop.");
            screen.DrawText(8, screen.Height - 4, "Press ESC or U to return to field.");
            return;
        }

        if (_selectedWeaponIndex >= weapons.Count) _selectedWeaponIndex = 0;

        screen.DrawText(8, 4, "Select Weapon (Cost: 0G | Fail = Destroy):");
        for (int i = 0; i < weapons.Count; i++)
        {
            Weapon w = weapons[i];
            string prefix = i == _selectedWeaponIndex ? " > " : "   ";
            string tag = (w == _player.EquippedWeapon) ? "[EQUIPPED]" : "[BAG]     ";
            screen.DrawText(8, 6 + i, $"{prefix}{tag} {w.DisplayName,-18} ATK:{w.Attack,-3} Sell:{w.SellPrice}G");
        }

        Weapon selected = weapons[_selectedWeaponIndex];
        int rate = GetSuccessRate(selected.Level);

        int infoY = 14;
        screen.DrawText(8, infoY, $"Target: {selected.DisplayName} -> +{selected.Level + 1} | Success Rate: {rate}%");
        screen.DrawText(8, infoY + 2, $"[1] Luck Charm (+15%): {(_useLuckCharm ? "ON " : "OFF")} (Owned: {_player.LuckCharms})");
        screen.DrawText(8, infoY + 3, $"[2] Safe Scroll (No Destroy): {(_useSafeScroll ? "ON " : "OFF")} (Owned: {_player.SafeScrolls})");

        screen.DrawText(8, infoY + 5, $"Status: {_message}");
        screen.DrawText(8, screen.Height - 4, "ENTER: Enhance | E: Equip | 1/2: Toggle Item | ESC/U: Close");
    }
}
