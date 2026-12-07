using System;
using Console3DAction.Scenes;

namespace Console3DAction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var game = new GameLoopManager();
                game.Run();
            }
            catch (Exception ex)
            {
                Console.ResetColor();
                Console.Clear();
                Console.WriteLine("실행 중 오류가 발생했습니다:");
                Console.WriteLine(ex.ToString());
                Console.WriteLine("\n아무 키나 누르면 종료합니다...");
                Console.ReadKey(true);
            }
        }
    }
}
