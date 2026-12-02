namespace ConsoleRpgGame;

public class Weapon
{
    public string Name { get; }
    public int BasePrice { get; }
    public int BaseAttack { get; }
    public int Level { get; set; }

    public Weapon(string name, int basePrice, int baseAttack, int level = 0)
    {
        Name = name;
        BasePrice = basePrice;
        BaseAttack = baseAttack;
        Level = level;
    }

    public int Attack => BaseAttack + (Level * (BaseAttack / 2 + 3));

    // 고강화일수록 판매 가치가 가파르게 상승 (지수적 증가)
    public int SellPrice => (int)(BasePrice * 0.6 * Math.Pow(1.85, Level));

    public string DisplayName => Level > 0 ? $"+{Level} {Name}" : Name;
}

public class PlayerState
{
    public int Gold { get; set; } = 150;
    public int Hp { get; set; } = 100;
    public int MaxHp { get; set; } = 100;

    public Weapon? EquippedWeapon { get; set; } = new Weapon("Rusty Dagger", 50, 5);
    public List<Weapon> InventoryWeapons { get; } = new();

    public int Potions { get; set; } = 2;
    public int LuckCharms { get; set; } = 1;       // 강화 확률 +15% 소모품
    public int SafeScrolls { get; set; } = 0;      // 파괴 방지 주문서 소모품

    public int Wood { get; set; } = 0;
    public int Fish { get; set; } = 0;

    public int TotalAttack => 5 + (EquippedWeapon?.Attack ?? 0);

    public void Equip(Weapon weapon)
    {
        if (EquippedWeapon != null)
        {
            InventoryWeapons.Add(EquippedWeapon);
        }
        InventoryWeapons.Remove(weapon);
        EquippedWeapon = weapon;
    }
}
