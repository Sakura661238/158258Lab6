using System;

    class ForLoopExample
    {
        static void Main()
        {
            // for loop: initialize i=0, condition i<=10 (inclusive), step i++ (increment by 1 each time)
            for (int i = 0; i <= 10; i++)
            {
                Console.Write(i + " "); // Output current i, separated by spaces
            }
            // Output result: 0 1 2 3 4 5 6 7 8 9 10
        }
    }
