using ConsoleEngine;

namespace Platformer;

internal class Program
{
    private static void Main(string[] args)
    {
        var game = new PlatformerGame();
        game.Run();
    }
}
