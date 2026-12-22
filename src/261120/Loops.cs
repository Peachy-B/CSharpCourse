static class Loops
{
    public static void Run()
    {
        // 횟수가 정해져 있을 때는 for문을 쓴다. 구구단은 8개 단에 9줄씩 출력한다.
        for (int dan = 2; dan <= 9; dan++)
        {
            Console.WriteLine($"=== {dan}단 ===");
            for (int num = 1; num <= 9; num++)
            {
                Console.WriteLine($"{dan} x {num} = {dan * num}");
            }
            Console.WriteLine();
        }

        // 종료 조건을 만족하면 break로 반복을 끝낸다.
        int grade = 0;
        while (true)
        {
            grade++;
            Console.WriteLine($"현재 등급 {grade}");
            if (grade >= 10) break;
        }
        Console.WriteLine("게임 종료");
    }
}
