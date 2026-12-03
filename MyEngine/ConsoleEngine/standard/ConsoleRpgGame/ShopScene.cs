using ConsoleEngine;

namespace ConsoleRpgGame;

public class ShopScene : Scene
{
    private readonly PlayerState _player;
    private int _selectedIndex = 0;
    private string _message = "Welcome! Buy gear/items or sell high-level weapons.";

    private record ShopItem(string Label, int Price, Action<PlayerState> OnBuy);

    private readonly List<ShopItem> _buyItems = new()
    {
        new ShopItem("Iron Sword (ATK +8)", 120, p => p.InventoryWeapons.Add(new Weapon("Iron Sword", 120, 8))),
        new ShopItem("Steel Greatsword (ATK +15)", 300, p => p.InventoryWeapons.Add(new Weapon("Steel Greatsword", 300, 15))),
        new ShopItem("Mythril Blade (ATK +28)", 750, p => p.InventoryWeapons.Add(new Weapon("Mythril Blade", 750, 28))),
        new ShopItem("HP Potion (Heal +50 HP)", 40, p => p.Potions++),
        new ShopItem("Luck Charm (+15% Enhance)", 100, p => p.LuckCharms++),
        new ShopItem("Safe Scroll (Prevent Break)", 250, p => p.SafeScrolls++)
    };

    public ShopScene(PlayerState player)
    {
        _player = player;
    }

    private List<(string Label, Action Execute)> BuildMenu()
    {
        var menu = new List<(string Label, Action Execute)>();

        foreach (var item in _buyItems)
        {
            var captured = item;
            menu.Add(($"[BUY]  {captured.Label,-30} ({captured.Price}G)", () =>
            {
                if (_player.Gold >= captured.Price)
                {
                    _player.Gold -= captured.Price;
                    captured.OnBuy(_player);
                    _message = $"Purchased {captured.Label}!";
                }
                else
                {
                    _message = "Not enough Gold!";
                }
            }));
        }

        if (_player.Wood > 0)
        {
            int total = _player.Wood * 15;
            menu.Add(($"[SELL] All Wood x{_player.Wood,-21} (+{total}G)", () =>
            {
                _player.Gold += total;
                _message = $"Sold Wood for {total}G!";
                _player.Wood = 0;
            }));
        }

        if (_player.Fish > 0)
        {
            int total = _player.Fish * 25;
            menu.Add(($"[SELL] All Fish x{_player.Fish,-21} (+{total}G)", () =>
            {
                _player.Gold += total;
                _message = $"Sold Fish for {total}G!";
                _player.Fish = 0;
            }));
        }

        foreach (var weapon in _player.InventoryWeapons.ToList())
        {
            var w = weapon;
            menu.Add(($"[SELL] Bag: {w.DisplayName,-25} (+{w.SellPrice}G)", () =>
            {
                _player.Gold += w.SellPrice;
                _player.InventoryWeapons.Remove(w);
                _message = $"Sold {w.DisplayName} for {w.SellPrice}G!";
            }));
        }

        if (_player.EquippedWeapon != null)
        {
            var eq = _player.EquippedWeapon;
            menu.Add(($"[SELL] Equipped: {eq.DisplayName,-20} (+{eq.SellPrice}G)", () =>
            {
                _player.Gold += eq.SellPrice;
                _player.EquippedWeapon = null;
                _message = $"Sold equipped {eq.DisplayName} for {eq.SellPrice}G!";
            }));
        }

        return menu;
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape)
        {
            PopScene();
            return;
        }

        var menu = BuildMenu();
        if (menu.Count == 0) return;

        if (key == ConsoleKey.UpArrow || key == KeyBindings.Get(GameAction.MoveUp))
        {
            _selectedIndex = (_selectedIndex - 1 + menu.Count) % menu.Count;
        }
        else if (key == ConsoleKey.DownArrow || key == KeyBindings.Get(GameAction.MoveDown))
        {
            _selectedIndex = (_selectedIndex + 1) % menu.Count;
        }
        else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar || key == KeyBindings.Get(GameAction.Interact))
        {
            menu[_selectedIndex].Execute();
            var updatedMenu = BuildMenu();
            if (_selectedIndex >= updatedMenu.Count)
            {
                _selectedIndex = Math.Max(0, updatedMenu.Count - 1);
            }
        }
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        UiHelper.DrawBox(screen, 3, 1, screen.Width - 6, screen.Height - 2, $"MERCHANT SHOP (GOLD: {_player.Gold}G)");

        var menu = BuildMenu();
        if (_selectedIndex >= menu.Count) _selectedIndex = Math.Max(0, menu.Count - 1);

        int maxVisible = 13;
        int start = Math.Max(0, _selectedIndex - maxVisible + 1);

        for (int i = 0; i < Math.Min(maxVisible, menu.Count - start); i++)
        {
            int idx = start + i;
            string prefix = idx == _selectedIndex ? " > " : "   ";
            screen.DrawText(6, 3 + i, prefix + menu[idx].Label);
        }

        screen.DrawText(6, screen.Height - 5, $"Status: {_message}");
        screen.DrawText(6, screen.Height - 3, "UP/DOWN: Browse | ENTER: Buy/Sell | ESC: Leave Shop");
    }
}
