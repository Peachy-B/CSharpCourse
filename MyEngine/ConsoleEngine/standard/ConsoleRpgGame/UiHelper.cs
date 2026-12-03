using ConsoleEngine;

namespace ConsoleRpgGame;

public static class UiHelper
{
    public static void DrawBox(Screen screen, int x, int y, int width, int height, string? title = null)
    {
        if (width < 2 || height < 2) return;

        screen.Draw(x, y, '+');
        screen.Draw(x + width - 1, y, '+');
        screen.Draw(x, y + height - 1, '+');
        screen.Draw(x + width - 1, y + height - 1, '+');

        for (int i = 1; i < width - 1; i++)
        {
            screen.Draw(x + i, y, '-');
            screen.Draw(x + i, y + height - 1, '-');
        }

        for (int j = 1; j < height - 1; j++)
        {
            screen.Draw(x, y + j, '|');
            screen.Draw(x + width - 1, y + j, '|');
            for (int i = 1; i < width - 1; i++)
            {
                screen.Draw(x + i, y + j, ' ');
            }
        }

        if (!string.IsNullOrEmpty(title))
        {
            string header = $"[ {title} ]";
            int tx = x + Math.Max(2, (width - header.Length) / 2);
            screen.DrawText(tx, y, header);
        }
    }
}
