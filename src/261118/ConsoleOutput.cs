using System;

namespace Day261118
{
    internal class ConsoleOutput
    {
        static void Main()
        {
            // 11월 18일 — 출력 방식, 캐릭터 정보, 게임 제목을 차례로 확인한다.
            Console.WriteLine("=== 콘솔 출력 ===");
            // Write는 같은 줄에 이어서 출력한다.
            Console.Write("안녕");
            Console.Write("하세요!");
            Console.WriteLine();

            /* WriteLine은 값을 출력한 뒤 줄을 바꾼다.
               자료형마다 출력 결과를 비교해 보자. */
            Console.WriteLine("게임을 시작합니다.");
            Console.WriteLine(100);
            Console.WriteLine(3.14);
            Console.WriteLine("문자열");
            Console.WriteLine(true);
            Console.WriteLine(false);

            Console.WriteLine("=== 캐릭터 변수 ===");
            Variables.Run();
            GameTitle.Run();
        }
    }
}
