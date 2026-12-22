using System;

namespace Day261118
{
    internal class GameTitle
    {
        public static void Run()
        {
            string title = "용사의 모험";
            double version = 1.01;

            // 문자열 보간으로 제목과 버전을 한 줄에 표시한다.
            string completeTitle = $"{title} v{version}";
            Console.WriteLine("====================");
            Console.WriteLine(completeTitle);
            Console.WriteLine("====================");
            Console.WriteLine();
            Console.WriteLine("모험자님, 반갑습니다!");
            Console.WriteLine("게임을 시작합니다.");
        }
    }
}
