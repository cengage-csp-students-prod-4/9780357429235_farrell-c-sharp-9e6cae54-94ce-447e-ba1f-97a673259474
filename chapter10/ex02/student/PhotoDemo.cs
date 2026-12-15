using System;
using static System.Console;
using System.Globalization;

class PhotoDemo
{
    static void Main()
    {
        Photo photo1 = new Photo();
        photo1.Width = 8;
        photo1.Height = 10;

        Photo photo2 = new Photo();
        photo2.Width = 8;
        photo2.Height = 9;

        MattedPhoto photo3 = new MattedPhoto();
        photo3.Width = 10;
        photo3.Height = 12;
        photo3.Color = "white";

        FramedPhoto photo4 = new FramedPhoto();
        photo4.Width = 8;
        photo4.Height = 10;
        photo4.Material = "silver";
        photo4.Style = "modern";

        WriteLine(photo1.ToString());
        WriteLine(photo2.ToString());
        WriteLine(photo3.ToString());
        WriteLine(photo4.ToString());
    }
}

public class Photo
{
    private int width;
    private int height;
    protected double price = 9.99;

    public Photo()
    {
    }

    public int Width
    {
        get { return width; }
        set
        {
            width = value;
            CalculatePrice();
        }
    }

    public int Height
    {
        get { return height; }
        set
        {
            height = value;
            CalculatePrice();
        }
    }

    public virtual double Price
    {
        get { return price; }
    }

    private void CalculatePrice()
    {
        if (width == 8 && height == 10)
            price = 3.99;
        else if (width == 10 && height == 12)
            price = 5.99;
        else
            price = 9.99;
    }

    public override string ToString()
    {
        return GetType().Name + "    " +
            Width + " X " + Height + "   Price: " +
            Price.ToString("C", CultureInfo.GetCultureInfo("en-US"));
    }
}

public class MattedPhoto : Photo
{
    public string Color;

    public MattedPhoto()
    {
    }

    public override double Price
    {
        get { return price + 10.00; }
    }

    public override string ToString()
    {
        return GetType().Name + "    " +
            Color + " matting " +
            Width + " X " + Height + "   Price: " +
            Price.ToString("C", CultureInfo.GetCultureInfo("en-US"));
    }
}

public class FramedPhoto : Photo
{
    public string Material;
    public string Style;

    public FramedPhoto()
    {
    }

    public override double Price
    {
        get { return price + 25.00; }
    }

    public override string ToString()
    {
        return GetType().Name + "    " +
            Style + ", " + Material + " frame. " +
            Width + " X " + Height + "   Price: " +
            Price.ToString("C", CultureInfo.GetCultureInfo("en-US"));
    }
}