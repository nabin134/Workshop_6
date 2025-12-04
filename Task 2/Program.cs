// See https://aka.ms/new-console-template for more information
using System;
using Task_2;
using static Task_2.MathOperations;
class Program
{
    static void Main(string[] args)
    {
        double originalPrice = 1000;

        Console.WriteLine("Original Price: " + originalPrice);

        // Call using FestivalDiscount
        double festivalPrice = DiscountCalculator.CalculateFinalPrice(
            originalPrice,
            DiscountCalculator.FestivalDiscount
        );
        Console.WriteLine("Festival Discount Price: " + festivalPrice);

        // Call using SeasonalDiscount
        double seasonalPrice = DiscountCalculator.CalculateFinalPrice(
            originalPrice,
            DiscountCalculator.SeasonalDiscount
        );
        Console.WriteLine("Seasonal Discount Price: " + seasonalPrice);

        // Call using NoDiscount
        double noDiscountPrice = DiscountCalculator.CalculateFinalPrice(
            originalPrice,
            DiscountCalculator.NoDiscount
        );
        Console.WriteLine("No Discount Price: " + noDiscountPrice);


        // ------------------------------
        // NEW: Call using Lambda (30% off)
        // ------------------------------
        double lambdaPrice = DiscountCalculator.CalculateFinalPrice(
            originalPrice,
            price => price * 0.70   // 30% discount
        );
        Console.WriteLine("Lambda 30% Discount Price: " + lambdaPrice);
    }
}
