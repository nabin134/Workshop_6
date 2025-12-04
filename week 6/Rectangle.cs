using System;


namespace week_6
{
    public class Rectangle
    {
        public double Length { get; }
        public double Width { get; }

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }

        // Expression-bodied methods
        public double Area() => Length * Width;
        public double Perimeter() => 2 * (Length + Width);
    }


}
