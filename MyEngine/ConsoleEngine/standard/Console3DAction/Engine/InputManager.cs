using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Console3DAction.Engine
{
    public static class InputManager
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        private static readonly Dictionary<ConsoleKey, bool> _curr = new();
        private static readonly Dictionary<ConsoleKey, bool> _prev = new();
        private static readonly Dictionary<ConsoleKey, float> _lastTapTime = new();
        private static readonly Dictionary<ConsoleKey, bool> _doubleTapped = new();

        private static readonly ConsoleKey[] _trackedKeys =
        {
            ConsoleKey.LeftArrow, ConsoleKey.RightArrow, ConsoleKey.UpArrow, ConsoleKey.DownArrow,
            ConsoleKey.Z, ConsoleKey.X, ConsoleKey.C, ConsoleKey.V,
            ConsoleKey.Enter, ConsoleKey.D1, ConsoleKey.D2, ConsoleKey.D3, ConsoleKey.Escape
        };

        public static void Update()
        {
            try
            {
                while (Console.KeyAvailable)
                {
                    Console.ReadKey(true);
                }
            }
            catch
            {
            }

            bool isFocused = true;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                IntPtr consoleHwnd = GetConsoleWindow();
                IntPtr fgHwnd = GetForegroundWindow();
                if (consoleHwnd != IntPtr.Zero && fgHwnd != IntPtr.Zero && consoleHwnd != fgHwnd)
                {
                    isFocused = false;
                }
            }

            foreach (var key in _trackedKeys)
            {
                _prev[key] = _curr.GetValueOrDefault(key, false);
                bool isDown = false;
                if (isFocused && RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    isDown = (GetAsyncKeyState((int)key) & 0x8000) != 0;
                }
                _curr[key] = isDown;

                _doubleTapped[key] = false;
                if (GetKeyDown(key))
                {
                    float now = Time.TotalTime;
                    if (now - _lastTapTime.GetValueOrDefault(key, -1f) < 0.25f)
                    {
                        _doubleTapped[key] = true;
                    }
                    _lastTapTime[key] = now;
                }
            }
        }

        public static bool GetKeyDown(ConsoleKey key) => _curr.GetValueOrDefault(key) && !_prev.GetValueOrDefault(key);
        public static bool GetKey(ConsoleKey key) => _curr.GetValueOrDefault(key);
        public static bool GetKeyUp(ConsoleKey key) => !_curr.GetValueOrDefault(key) && _prev.GetValueOrDefault(key);
        public static bool GetDoubleTap(ConsoleKey key) => _doubleTapped.GetValueOrDefault(key);
    }
}
