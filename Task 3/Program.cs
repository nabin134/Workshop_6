// See https://aka.ms/new-console-template for more information
using System;
class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 2, 5, 12, 18, 7, 25, 30 };

        Console.WriteLine("Even Numbers:");
        ProcessNumbers(numbers, n => n % 2 == 0);

        Console.WriteLine("\nNumbers Greater Than 10:");
        ProcessNumbers(numbers, n => n > 10);
    }

    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int num in numbers)
        {
            if (condition(num))
            {
                Console.WriteLine(num);
            }
        }
    }
}

