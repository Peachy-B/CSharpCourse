using System.Diagnostics;

namespace Console3DAction.Engine
{
    public static class Time
    {
        public static float DeltaTime { get; private set; }
        public static float TotalTime { get; private set; }
        private static readonly Stopwatch _sw = Stopwatch.StartNew();
        private static double _lastTime = 0;

        public static void Update()
        {
            double current = _sw.Elapsed.TotalSeconds;
            DeltaTime = (float)(current - _lastTime);
            if (DeltaTime > 0.1f) DeltaTime = 0.1f;
            TotalTime = (float)current;
            _lastTime = current;
        }
    }
}
