using System;
using static System.Console;
using System.Globalization;

class JobDemo
{
    static void Main()
    {
        Job job1 = new Job(111, "Smith", "exterior paint", 20);
        Job job2 = new Job(222, "Johnson", "plumbing", 10);
        Job job3 = new Job(111, "Smith", "interior paint", 15);

        WriteLine(job1.ToString());
        WriteLine(job2.ToString());
        WriteLine(job3.ToString());

        WriteLine("Job 1 equals Job 2: " + job1.Equals(job2));
        WriteLine("Job 1 equals Job 3: " + job1.Equals(job3));

        WriteLine("Job 1 hash code: " + job1.GetHashCode());
        WriteLine("Job 2 hash code: " + job2.GetHashCode());
        WriteLine("Job 3 hash code: " + job3.GetHashCode());
    }
}

public class Job
{
    private const double RATE = 45.00;
    private double hours;
    private double price;

    public int JobNumber { get; set; }
    public string Customer { get; set; }
    public string Description { get; set; }

    public double Hours
    {
        get
        {
            return hours;
        }
        set
        {
            hours = value;
            price = hours * RATE;
        }
    }

    public double Price
    {
        get
        {
            return price;
        }
    }

    public Job(int jobNumber, string customer,
        string description, double hours)
    {
        JobNumber = jobNumber;
        Customer = customer;
        Description = description;
        Hours = hours;
    }

    public override bool Equals(object obj)
    {
        if (obj is Job)
        {
            Job otherJob = (Job)obj;
            return JobNumber == otherJob.JobNumber;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return JobNumber;
    }

    public override string ToString()
    {
        return "Job " + JobNumber + " " + Customer + " " +
            Description + " " + Hours + " hours @" +
            RATE.ToString("C", CultureInfo.GetCultureInfo("en-US")) +
            " per hour. Total price is " +
            Price.ToString("C", CultureInfo.GetCultureInfo("en-US"));
    }
}