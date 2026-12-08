using System;
using static System.Console;
using System.Globalization;

class PaintingEstimate
{
    static void Main()
    {
        double length, width, cost;

        Write("Enter length of the room in feet >> ");
        length = Convert.ToDouble(ReadLine());

        Write("Enter width of room in feet >> ");
        width = Convert.ToDouble(ReadLine());

        cost = CalculateCost(length, width);

        WriteLine("Cost of job for {0} X {1} foot room is {2}",
            length, width,
            cost.ToString("C", CultureInfo.GetCultureInfo("en-US")));
    }

    static double CalculateCost(double length, double width)
    {
        const double HEIGHT = 9;
        const double PRICE_PER_SQUARE_FOOT = 6;

        double wallArea = 2 * (length + width) * HEIGHT;
        double cost = wallArea * PRICE_PER_SQUARE_FOOT;

        return cost;
    }
}