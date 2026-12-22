// 11월 23일 — 같은 클래스로 만든 두 객체는 각자 이름과 체력을 기억한다.
Enemy slimeA = new Enemy();
Enemy slimeB = new Enemy();
slimeA.Name = "slime_A";
slimeA.Hp = 20;
slimeB.Name = "slime_B";
slimeB.Hp = 40;
slimeA.Hello();
slimeB.Hello();

// 생성자를 사용하면 객체를 만드는 순간 이름과 체력을 함께 정할 수 있다.
Player hero = new Player("용사", 100);
Player slime = new Player("슬라임", 30);
Console.WriteLine("공격 전");
hero.PrintStatus();
slime.PrintStatus();

Console.WriteLine("용사만 피해 30을 받은 뒤");
hero.TakeDamage(30);
hero.PrintStatus();
slime.PrintStatus();

class Player
{
    public string Name;
    public int Hp;

    public Player(string name, int hp)
    {
        Name = name;
        Hp = hp;
    }

    public void TakeDamage(int damage)
    {
        Hp -= damage;
    }

    public void PrintStatus()
    {
        Console.WriteLine($"{Name} 체력 {Hp}");
    }
}
