// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;
using Task_6;

public class Program
{
    static void Main()
    {
        List<Tourbooking> tours = new List<Tourbooking>()
        {
            new Tourbooking { CustomerName = "Rita", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
            new Tourbooking { CustomerName = "Hari", Destination = "Dubai", Price = 45000, DurationInDay = 5, IsInternational = true },
            new Tourbooking { CustomerName = "Sita", Destination = "Chitwan", Price = 12000, DurationInDay = 4, IsInternational = false },
            new Tourbooking { CustomerName = "Ramesh", Destination = "Thailand", Price = 38000, DurationInDay = 6, IsInternational = true }
        };

        // 1️⃣ Tours above Rs. 10,000

        var expensiveTours = tours.Where(t => t.Price > 10000);

        Console.WriteLine("Tours above Rs. 10,000:");
        foreach (var t in expensiveTours)
            Console.WriteLine($"{t.CustomerName} - {t.Destination} - Rs.{t.Price}");


        // 2️⃣ Tours with duration more than 4 days

        var longTours = tours.Where(t => t.DurationInDay > 4);

        Console.WriteLine("\nTours with duration more than 4 days:");
        foreach (var t in longTours)
            Console.WriteLine($"{t.CustomerName} - {t.Destination} - {t.DurationInDay} days");


        // 3️⃣ Project + Sort + Display 

        var filteredTours = tours.Where(t => t.Price > 10000);

        var projectedList = filteredTours.Select(t => new
        {
            CustomerName = t.CustomerName,
            Destination = t.Destination,
            Category = t.IsInternational ? "International" : "Domestic",
            Price = t.Price
        });

        var sortedList = projectedList
            .OrderBy(t => t.Category)   // Domestic first
            .ThenBy(t => t.Price);      // And by Price

        Console.WriteLine("\nFinal Sorted Report:");
        foreach (var item in sortedList)
        {
            Console.WriteLine(
                $"Customer: {item.CustomerName}\n" +
                $"Destination: {item.Destination}\n" +
                $"Category: {item.Category}\n" +
                $"Price: Rs. {item.Price}\n"
            );
        }
    }
}