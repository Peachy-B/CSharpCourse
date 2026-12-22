// 클래스에 몬스터가 갖는 정보와 그 정보를 사용하는 기능을 함께 정의한다.
class Enemy
{
    public string Name = "";
    public int Hp;

    public void Hello()
    {
        Console.WriteLine($"{Name}의 체력 {Hp}");
    }
}
