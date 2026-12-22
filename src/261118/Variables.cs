using System;

namespace Day261118
{
    internal class Variables
    {
        public static void Run()
        {
            // 저장할 값에 맞는 자료형을 선택한다.
            int level = 1;
            double speed = 3.5;
            string playerName = "용사";
            bool isAlive = true;

            Console.WriteLine($"레벨 {level}");
            Console.WriteLine($"이동 속도 {speed}");
            Console.WriteLine($"이름 {playerName}");
            Console.WriteLine($"생존 여부 {isAlive}");

            // 이미 선언한 변수에는 자료형을 다시 쓰지 않는다.
            level = 2;
            Console.WriteLine($"레벨 변경 후 {level}");
        }
    }
}
