namespace Platformer;

public class LevelData
{
    public float PlayerStartX { get; }
    public float PlayerStartY { get; }
    public List<Platform> Platforms { get; }
    public List<Coin> Coins { get; }
    public List<Spike> Spikes { get; }
    public Goal Goal { get; }

    public LevelData(
        float playerStartX,
        float playerStartY,
        List<Platform> platforms,
        List<Coin> coins,
        List<Spike> spikes,
        Goal goal)
    {
        PlayerStartX = playerStartX;
        PlayerStartY = playerStartY;
        Platforms = platforms;
        Coins = coins;
        Spikes = spikes;
        Goal = goal;
    }

    public static LevelData CreateStage1(int width, int height)
    {
        var platforms = new List<Platform>
        {
            // 바닥 발판
            new Platform(0, height - 1, width),
            // 계단형 및 공중 발판
            new Platform(4, height - 4, 8),
            new Platform(16, height - 7, 8),
            new Platform(28, height - 10, 7, isMoving: true, moveRange: 8, speed: 5f),
            new Platform(12, height - 13, 9),
            new Platform(2, height - 16, 7),
            new Platform(15, height - 19, 10),
            new Platform(31, height - 21, 14)
        };

        var coins = new List<Coin>
        {
            new Coin(7, height - 5),
            new Coin(19, height - 8),
            new Coin(32, height - 11),
            new Coin(16, height - 14),
            new Coin(5, height - 17),
            new Coin(20, height - 20)
        };

        var spikes = new List<Spike>
        {
            new Spike(13, height - 2),
            new Spike(14, height - 2),
            new Spike(24, height - 2),
            new Spike(25, height - 2),
            new Spike(18, height - 14)
        };

        var goal = new Goal(41, height - 22);

        return new LevelData(2f, height - 2f, platforms, coins, spikes, goal);
    }
}
