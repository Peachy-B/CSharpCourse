using ConsoleEngine;

namespace ConsoleRpgGame;

public class PauseScene : Scene
{
    private readonly string[] _options = { "Resume Game", "Settings", "Exit Game" };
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
            switch (_selectedIndex)
            {
                case 0: // Resume
                    PopScene();
                    break;
                case 1: // Settings
                    PushScene(new SettingsScene());
                    break;
                case 2: // Exit
                    QuitGame();
                    break;
            }
        }
        else if (key == KeyBindings.Get(GameAction.Pause))
        {
            PopScene();
        }
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        int boxW = 34;
        int boxH = 12;
        int bx = (screen.Width - boxW) / 2;
        int by = (screen.Height - boxH) / 2;

        UiHelper.DrawBox(screen, bx, by, boxW, boxH, "PAUSED");

        for (int i = 0; i < _options.Length; i++)
        {
            string prefix = i == _selectedIndex ? " > " : "   ";
            screen.DrawText(bx + 6, by + 3 + i * 2, prefix + _options[i]);
        }

        screen.DrawText(bx + 4, by + boxH - 2, "ENTER: Select | ESC: Resume");
    }
}
