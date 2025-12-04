using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    public delegate double DiscountStrategy(double price);

    public class DiscountCalculator
    {
        public static double FestivalDiscount(double price) => price * 0.80;  // 20% off
        public static double SeasonalDiscount(double price) => price * 0.90;  // 10% off
        public static double NoDiscount(double price) => price;               // same price


        // NEW METHOD
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);
    }

}
