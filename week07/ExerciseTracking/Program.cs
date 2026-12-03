using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        Running running = new Running("03 Dec 2026", 30, 5.0);
        Cycling cycling = new Cycling("03 Dec 2026", 45, 20.0);
        Swimming swimming = new Swimming("03 Dec 2026", 30, 20);

        List<Activity> activities = new List<Activity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}