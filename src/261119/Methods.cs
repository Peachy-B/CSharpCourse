using System;

namespace Day261119
{
    internal class Methods
    {
        static void Main()
        {
            // 11월 19일 — 제목은 직접 출력하고, 덧셈 결과는 돌려받아 출력한다.
            PrintTitle();
            int result = Add(3, 5);
            Console.WriteLine(result);

            Console.WriteLine("두 수의 교환");
            Swap.Run();
        }

        static void PrintTitle()
        {
            Console.WriteLine("두 수의 합");
        }

        static int Add(int a, int b)
        {
            return a + b;
        }
    }
}
