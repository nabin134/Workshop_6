// See https://aka.ms/new-console-template for more information
namespace Task1;
using System;
using week_6;
class Program
{
    static void Main(string[] args)
    {
        // Create a Rectangle object
        Rectangle rect = new Rectangle(10, 5);

        // Display results
        Console.WriteLine($"Length: {rect.Length}");
        Console.WriteLine($"Width: {rect.Width}");
        Console.WriteLine($"Area: {rect.Area()}");
        Console.WriteLine($"Perimeter: {rect.Perimeter()}");
    }
}