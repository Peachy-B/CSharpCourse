namespace ConsoleRpgGame;

public enum GameAction
{
    MoveUp,
    MoveDown,
    MoveLeft,
    MoveRight,
    Interact,
    Enhance,
    Pause
}

public static class KeyBindings
{
    private static readonly Dictionary<GameAction, ConsoleKey> _keys = new()
    {
        { GameAction.MoveUp, ConsoleKey.W },
        { GameAction.MoveDown, ConsoleKey.S },
        { GameAction.MoveLeft, ConsoleKey.A },
        { GameAction.MoveRight, ConsoleKey.D },
        { GameAction.Interact, ConsoleKey.E },
        { GameAction.Enhance, ConsoleKey.U },
        { GameAction.Pause, ConsoleKey.Escape }
    };

    public static ConsoleKey Get(GameAction action) => _keys[action];

    public static void Set(GameAction action, ConsoleKey key)
    {
        _keys[action] = key;
    }

    public static IReadOnlyDictionary<GameAction, ConsoleKey> All => _keys;

    public static string GetActionLabel(GameAction action) => action switch
    {
        GameAction.MoveUp => "Move Up",
        GameAction.MoveDown => "Move Down",
        GameAction.MoveLeft => "Move Left",
        GameAction.MoveRight => "Move Right",
        GameAction.Interact => "Interact / Gather / Fight",
        GameAction.Enhance => "Open Enhance",
        GameAction.Pause => "Pause Menu",
        _ => action.ToString()
    };
}
