using System;

class DivisibleBy3And4
{
    static void Main()
    {
        Console.WriteLine("Numbers between 1 and 100 divisible by both 3 and 4:");
        for (int i = 0; i <= 100; i++)
        {
            if (i % 3 == 0 && i % 4 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}