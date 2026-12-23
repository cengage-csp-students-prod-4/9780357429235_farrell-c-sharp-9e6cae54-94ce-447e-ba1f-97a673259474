using System;
using static System.Console;
using System.Globalization;

class SubscriptExceptionTest
{
    static void Main()
    {
        double[] numbers = { 1.1, 2.2, 3.3, 4.4, 5.5,
                             6.6, 7.7, 8.8, 9.9, 10.1 };

        int subscript;

        try
        {
            while (true)
            {
                Write("Enter a subscript or 99 to quit: ");

                if (!int.TryParse(ReadLine(), out subscript))
                    break;

                if (subscript == 99)
                    break;

                WriteLine(numbers[subscript]);
            }
        }
        catch (IndexOutOfRangeException)
        {
            WriteLine("Index was outside the bounds of the array.");
        }
    }
}