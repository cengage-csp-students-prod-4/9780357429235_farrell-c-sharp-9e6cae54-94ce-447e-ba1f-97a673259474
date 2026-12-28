using System;
using static System.Console;
using System.Globalization;

class FindSquareRoot
{
    static void Main()
    {
        double number;
        double sqrt = 0;

        Write("Enter a number ");

        try
        {
            number = Convert.ToDouble(ReadLine());

            if (number < 0)
            {
                throw new ApplicationException("Number can't be negative.");
            }

            sqrt = Math.Sqrt(number);
        }
        catch (FormatException)
        {
            WriteLine("Error: Invalid number.");
            sqrt = 0;
        }
        catch (OverflowException)
        {
            WriteLine("Error: Number is out of range.");
            sqrt = 0;
        }
        catch (ApplicationException ex)
        {
            WriteLine("Error: " + ex.Message);
            sqrt = 0;
        }

        WriteLine("Square root is " + sqrt);
    }
}