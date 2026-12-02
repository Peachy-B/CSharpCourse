using ConsoleEngine;

namespace ConsoleRpgGame;

public class TitleScene : Scene
{
    private readonly string[] _options = { "Start Game", "Settings", "Exit Game" };
    private int _selectedIndex = 0;

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.UpArrow || key == KeyBindings.Get(GameAction.MoveUp))
        {
            _selectedIndex = (_selectedIndex - 1 + _options.Length) % _options.Length;
        }
        else if (key == ConsoleKey.DownArrow || key == KeyBindings.Get(GameAction.MoveDown))
        {
            _selectedIndex = (_selectedIndex + 1) % _options.Length;
        }
        else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar || key == KeyBindings.Get(GameAction.Interact))
        {
            ExecuteSelected();
        }
    }

    private void ExecuteSelected()
    {
        switch (_selectedIndex)
        {
            case 0: // Start Game
                ChangeTo(new FieldScene(new PlayerState()));
                break;
            case 1: // Settings
                PushScene(new SettingsScene());
                break;
            case 2: // Exit Game
                QuitGame();
                break;
        }
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        UiHelper.DrawBox(screen, 2, 1, screen.Width - 4, screen.Height - 2, "CONSOLE RPG : FORGE & FIELD");

        screen.DrawText(16, 5, "=== BLACKSMITH & ADVENTURER ===");
        screen.DrawText(14, 7, "Hunt, Fish, Chop, Forge, and Sell High!");

        for (int i = 0; i < _options.Length; i++)
        {
            string prefix = i == _selectedIndex ? " > " : "   ";
            screen.DrawText(22, 11 + i * 2, prefix + _options[i]);
        }

        screen.DrawText(12, screen.Height - 4, "Use UP/DOWN to select, ENTER to confirm.");
    }
}
