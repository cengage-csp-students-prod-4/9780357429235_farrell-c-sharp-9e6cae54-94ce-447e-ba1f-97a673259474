using System;
using static System.Console;
using System.Globalization;

class SalesLetter
{
    static void Main()
    {
        WriteLine("From");
        DisplayContactInfo();

        WriteLine("____________________________");
        WriteLine();
        WriteLine("Dear Client,");
        WriteLine("We provide high-quality technology services.");
        WriteLine("Our goal is to help your business succeed.");
        WriteLine("Feel free to contact us at any time.");

        DisplayContactInfo();

        WriteLine("     *********");
        WriteLine();
        WriteLine("We look forward to working with you.");
        WriteLine("Thank you for choosing our company.");

        DisplayContactInfo();
    }

    public static void DisplayContactInfo()
    {
        WriteLine("Advanced Technology Solutions");
        WriteLine("Phone: 555-1234     Cell: 555-5678");
        WriteLine("Email: contact@example.com");
        WriteLine("On the Web at www.example.com");
    }
}