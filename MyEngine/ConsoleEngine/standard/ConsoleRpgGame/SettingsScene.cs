using ConsoleEngine;

namespace ConsoleRpgGame;

public class SettingsScene : Scene
{
    private readonly GameAction[] _actions = Enum.GetValues<GameAction>();
    private int _selectedIndex = 0;
    private bool _waitingForKey = false;

    public override void Input(ConsoleKey key)
    {
        if (_waitingForKey)
        {
            if (key != ConsoleKey.Enter)
            {
                KeyBindings.Set(_actions[_selectedIndex], key);
            }
            _waitingForKey = false;
            return;
        }

        if (key == ConsoleKey.UpArrow)
        {
            _selectedIndex = (_selectedIndex - 1 + _actions.Length + 1) % (_actions.Length + 1);
        }
        else if (key == ConsoleKey.DownArrow)
        {
            _selectedIndex = (_selectedIndex + 1) % (_actions.Length + 1);
        }
        else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar)
        {
            if (_selectedIndex == _actions.Length)
            {
                PopScene();
            }
            else
            {
                _waitingForKey = true;
            }
        }
        else if (key == ConsoleKey.Escape)
        {
            PopScene();
        }
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        UiHelper.DrawBox(screen, 6, 2, screen.Width - 12, screen.Height - 4, "SETTINGS - KEY BINDINGS");

        for (int i = 0; i < _actions.Length; i++)
        {
            GameAction action = _actions[i];
            string prefix = i == _selectedIndex ? " > " : "   ";
            string keyName = (_waitingForKey && i == _selectedIndex)
                ? "[ PRESS ANY KEY ]"
                : $"[{KeyBindings.Get(action)}]";

            string line = $"{prefix}{KeyBindings.GetActionLabel(action),-26} : {keyName}";
            screen.DrawText(10, 5 + i * 2, line);
        }

        string backPrefix = _selectedIndex == _actions.Length ? " > " : "   ";
        screen.DrawText(10, 5 + _actions.Length * 2 + 1, $"{backPrefix}Back");

        screen.DrawText(10, screen.Height - 4, "UP/DOWN: Select | ENTER: Rebind | ESC: Return");
    }
}
