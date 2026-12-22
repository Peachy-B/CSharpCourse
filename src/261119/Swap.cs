using System;

namespace Day261119
{
    internal class Swap
    {
        public static void Run()
        {
            int a = 1;
            int b = 5;
            Console.WriteLine($"교환 전 {a} {b}");
            SwapByValue(a, b);
            Console.WriteLine($"값 전달 후 {a} {b}");

            SwapByReference(ref a, ref b);
            Console.WriteLine($"참조 전달 후 {a} {b}");
        }

        static void SwapByValue(int a, int b)
        {
            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine($"값 전달 메서드 안 {a} {b}");
        }

        static void SwapByReference(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
    }
}
