using System;
using static System.Console;
using System.Globalization;

class LetterDemo
{
    static void Main()
    {
        Letter letter = new Letter();
        letter.Name = "John Smith";
        letter.Date = "12/14/2026";

        CertifiedLetter certifiedLetter = new CertifiedLetter();
        certifiedLetter.Name = "Mary Johnson";
        certifiedLetter.Date = "12/15/2026";
        certifiedLetter.TrackingNumber = "123456789";

        WriteLine(letter.ToString());
        WriteLine(certifiedLetter.ToString());
    }
}

public class Letter
{
    public string Name { get; set; }
    public string Date { get; set; }

    public Letter()
    {
    }

    public override string ToString()
    {
        return GetType().Name + ": " + Name + " " + Date;
    }
}

public class CertifiedLetter : Letter
{
    public string TrackingNumber { get; set; }

    public CertifiedLetter()
    {
    }

    public override string ToString()
    {
        return base.ToString() + " " + TrackingNumber;
    }
}