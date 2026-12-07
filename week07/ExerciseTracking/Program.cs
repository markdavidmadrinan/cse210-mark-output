using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a list of activities
        List<Activity> activities = new List<Activity>();

        // Create one activity for each type
        Running running = new Running(
            new DateTime(2026, 12, 1), 30, 3.0);

        Cycling cycling = new Cycling(
            new DateTime(2026, 12, 2), 30, 15.0);

        Swimming swimming = new Swimming(
            new DateTime(2026, 12, 3), 30, 20);

        // Add activities to the same list
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display the summary of each activity
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}