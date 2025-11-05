using System;

class Program
{
    static void Main(string[] args)
    {
        int Result = 0;
        do
        {
            Console.WriteLine("Result: " + Result);
            Result += 1;
        } while (Result >= 0);
    }
}
