using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running running = new Running(
            "03 Oct 1987", 17, 9.8);

        Cycling cycling = new Cycling(
            "04 Nov 2087", 31, 12.0);

        Swimming swimming = new Swimming(
            "05 December 4187", 25, 42);

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}