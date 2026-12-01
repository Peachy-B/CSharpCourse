using ConsoleEngine;

namespace Platformer;

public class JumpCommand : ICommand
{
    private readonly PlatformerGame _game;

    public JumpCommand(PlatformerGame game)
    {
        _game = game;
    }

    public void Execute()
    {
        _game.Jump();
    }
}
