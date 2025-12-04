// See https://aka.ms/new-console-template for more information
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // 1. LIST OF NUMBERS
        int[] numbers = { 1, 2, 3, 4, 5 };

        // LINQ to square each number
        var squared = numbers.Select(n => n * n);

        Console.WriteLine("Squared Numbers:");
        foreach (var n in squared)
        {
            Console.WriteLine(n);
        }

        // 2. FILTERING BOOKS ( > 1000 )

        List<Book> books = new List<Book>()
        {
            new Book { Title = "Book A", Price = 800 },
            new Book { Title = "Book B", Price = 1500 },
            new Book { Title = "Book C", Price = 2500 },
            new Book { Title = "Book D", Price = 900 }
        };

        var premiumBooks = books.Where(b => b.Price > 1000);

        Console.WriteLine("\nPremium Books (Price > 1000):");
        foreach (var b in premiumBooks)
        {
            Console.WriteLine(b.Title + " - Rs. " + b.Price);
        }



        // 3. SORTING STUDENT NAMES

        List<Student> students = new List<Student>()
        {
            new Student { Name = "Sita" },
            new Student { Name = "Arjun" },
            new Student { Name = "Bibek" },
            new Student { Name = "Kavita" },
            new Student { Name = "Manish" },
            new Student { Name = "Hari" },
            new Student { Name = "Subin" },
            new Student { Name = "Nischal" },
            new Student { Name = "Priya" },
            new Student { Name = "Om" }
        };

        var sortedStudents = students.OrderBy(s => s.Name);

        Console.WriteLine("\nSorted Student Names:");
        foreach (var s in sortedStudents)
        {
            Console.WriteLine(s.Name);
        }
    }
}

class Book
{
    public string Title { get; set; }
    public int Price { get; set; }
}

class Student
{
    public string Name { get; set; }
}

