// See https://aka.ms/new-console-template for more information
using System;
using System.Linq;
using System.Collections.Generic;

class CashierSales
{
    public string Name { get; set; }
    public double Sales { get; set; }
}

class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Music
{
    public string Title { get; set; }
    public int Duration { get; set; } // in seconds
}

public class Program
{
    static void Main()
    {
        // 1. AGGREGATION OPERATORS

        List<CashierSales> salesList = new List<CashierSales>()
        {
            new CashierSales { Name = "A", Sales = 5000 },
            new CashierSales { Name = "B", Sales = 7000 },
            new CashierSales { Name = "C", Sales = 3000 }
        };

        int totalCashiers = salesList.Count();
        double totalSales = salesList.Sum(c => c.Sales);
        double highest = salesList.Max(c => c.Sales);
        double lowest = salesList.Min(c => c.Sales);
        double average = salesList.Average(c => c.Sales);

        Console.WriteLine("Total Cashiers: " + totalCashiers);
        Console.WriteLine("Total Sales: " + totalSales);
        Console.WriteLine("Highest Sale: " + highest);
        Console.WriteLine("Lowest Sale: " + lowest);
        Console.WriteLine("Average Sale: " + average);


        // 2. QUANTIFIER OPERATORS (Any / All)

        List<Applicant> applicants = new List<Applicant>()
        {
            new Applicant { Name = "Rita", Age = 20 },
            new Applicant { Name = "Hari", Age = 17 },
            new Applicant { Name = "Suman", Age = 19 }
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("\nAny applicant under 18? " + anyUnder18);
        Console.WriteLine("Are all applicants above 16? " + allAbove16);


        // 3. ELEMENT OPERATORS (First, Last, FirstOrDefault)

        List<Music> songs = new List<Music>()
        {
            new Music { Title = "Song A", Duration = 150 },
            new Music { Title = "Song B", Duration = 260 },
            new Music { Title = "Song C", Duration = 380 },
            new Music { Title = "Song D", Duration = 500 }
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();
        var firstAbove4Min = songs.First(s => s.Duration > 240); // 4 min = 240 sec
        var safeLongSong = songs.FirstOrDefault(s => s.Duration > 600); // >10 min

        Console.WriteLine("\nFirst Song: " + firstSong.Title);
        Console.WriteLine("Last Song: " + lastSong.Title);
        Console.WriteLine("First song above 4 minutes: " + firstAbove4Min.Title);

        if (safeLongSong == null)
            Console.WriteLine("No song longer than 10 minutes (safe result: null)");
        else
            Console.WriteLine("Song longer than 10 minutes: " + safeLongSong.Title);
    }
}