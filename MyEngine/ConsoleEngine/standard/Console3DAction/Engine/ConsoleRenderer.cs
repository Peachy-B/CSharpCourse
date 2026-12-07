using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Console3DAction.Engine
{
    public class ConsoleRenderer
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll")]
        private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

        [DllImport("kernel32.dll")]
        private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

        public int Width { get; }
        public int Height { get; }
        private readonly char[,] _buffer;
        private readonly string[,] _colorBuffer;
        private readonly StringBuilder _sb = new();
        private readonly bool _useAnsi;

        public ConsoleRenderer(int width = 84, int height = 26)
        {
            Width = width;
            Height = height;
            _buffer = new char[height, width];
            _colorBuffer = new string[height, width];

            try
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.CursorVisible = false;
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    if (Console.WindowWidth < width || Console.WindowHeight < height)
                    {
                        Console.SetWindowSize(Math.Max(Console.WindowWidth, width), Math.Max(Console.WindowHeight, height));
                    }
                }
            }
            catch
            {
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                IntPtr handle = GetStdHandle(-11);
                if (handle != IntPtr.Zero && GetConsoleMode(handle, out uint mode))
                {
                    _useAnsi = SetConsoleMode(handle, mode | 0x0004);
                }
            }
            else
            {
                _useAnsi = true;
            }

            try
            {
                Console.Clear();
            }
            catch
            {
            }
        }

        public void Clear()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _buffer[y, x] = ' ';
                    _colorBuffer[y, x] = "\x1b[0m";
                }
            }
        }

        private static bool IsWideChar(char c)
        {
            return (c >= 0xAC00 && c <= 0xD7A3) ||
                   (c >= 0x1100 && c <= 0x11FF) ||
                   (c >= 0x3130 && c <= 0x318F) ||
                   (c >= 0x4E00 && c <= 0x9FFF) ||
                   (c >= 0xFF01 && c <= 0xFF60);
        }

        public void DrawText(int x, int y, string text, string ansiColor = "\x1b[37m")
        {
            if (y < 0 || y >= Height || string.IsNullOrEmpty(text)) return;

            int px = x;
            foreach (char ch in text)
            {
                int w = IsWideChar(ch) ? 2 : 1;
                if (px >= 0 && px + w - 1 < Width)
                {
                    _buffer[y, px] = ch;
                    _colorBuffer[y, px] = ansiColor;
                    if (w == 2)
                    {
                        _buffer[y, px + 1] = '\0';
                        _colorBuffer[y, px + 1] = ansiColor;
                    }
                }
                px += w;
            }
        }

        public void DrawSprite(int x, int y, string[] sprite, string ansiColor = "\x1b[37m")
        {
            for (int row = 0; row < sprite.Length; row++)
            {
                DrawText(x, y + row, sprite[row], ansiColor);
            }
        }

        public void Render()
        {
            _sb.Clear();
            if (_useAnsi)
            {
                _sb.Append("\x1b[?25l\x1b[H");
            }
            else
            {
                try { Console.SetCursorPosition(0, 0); } catch { }
            }

            string lastColor = "";
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    char c = _buffer[y, x];
                    if (c == '\0') continue;

                    if (_useAnsi)
                    {
                        string col = _colorBuffer[y, x];
                        if (col != lastColor)
                        {
                            _sb.Append(col);
                            lastColor = col;
                        }
                    }
                    _sb.Append(c);
                }
                if (y < Height - 1) _sb.AppendLine();
            }

            if (_useAnsi) _sb.Append("\x1b[0m");
            Console.Write(_sb.ToString());
        }
    }
}
