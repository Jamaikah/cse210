using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        activities.Add(new Running("12 Nov 2025", 45, 5));
        activities.Add(new Running("3 Oct 2026", 38, 5.01));
        activities.Add(new Cycling("20 Jun 2023", 60, 15.0));
        activities.Add(new Swimming("25 Feb 2024", 25, 30));

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}