using System;
using static System.Console;
using System.Globalization;

class ConvertMilesToKilometers
{
    static void Main()
    {
        double miles, kilometers;

        Write("Enter number of miles >> ");
        miles = Convert.ToDouble(ReadLine());

        kilometers = ConvertToKilometers(miles);

        WriteLine("{0} miles is {1} kilometers", miles, kilometers);
    }

    public static double ConvertToKilometers(double miles)
    {
        const double CONVERSION_RATE = 1.60934;

        return miles * CONVERSION_RATE;
    }
}