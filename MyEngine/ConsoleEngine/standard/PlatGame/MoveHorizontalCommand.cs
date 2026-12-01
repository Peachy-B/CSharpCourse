using ConsoleEngine;

namespace Platformer;

public class MoveHorizontalCommand : ICommand
{
    private readonly PlatformerGame _game;
    private readonly int _direction;

    public MoveHorizontalCommand(PlatformerGame game, int direction)
    {
        _game = game;
        _direction = direction;
    }

    public void Execute()
    {
        _game.MoveHorizontal(_direction);
    }
}
