namespace Platformer;

public class Coin
{
    public int X { get; }
    public int Y { get; }
    public bool IsCollected { get; set; }

    public Coin(int x, int y)
    {
        X = x;
        Y = y;
        IsCollected = false;
    }
}
