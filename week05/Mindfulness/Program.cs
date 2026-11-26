// Showing Creativity and Exceeding Requirements:
//  I added counters to keep track of how many times the user completes each activity. I also added a
// new menu option to display individual activity counts and the total number of activities completed.

using System;
class Program
{
    static void Main(string[] args)
    {
        string choice = "";

        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;

        while (choice != "5")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity statistics");
            Console.WriteLine("  5. Quit");

            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                breathingCount++;
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                reflectingCount++;
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                listingCount++;
            }
            else if (choice == "4")
            {
                Console.Clear();

                int totalActivities = breathingCount + reflectingCount + listingCount;

                Console.WriteLine("Activity Statistics");
                Console.WriteLine("----------------------------");
                Console.WriteLine($"Breathing Activity: {breathingCount}");
                Console.WriteLine($"Reflecting Activity: {reflectingCount}");
                Console.WriteLine($"Listing Activity: {listingCount}");
                Console.WriteLine("----------------------------");
                Console.WriteLine($"Total activities: {totalActivities}");

                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
            else if (choice == "5")
            {
                Console.WriteLine("Thank you for using the Mindfulness Program!");
            }
            else
            {
                Console.WriteLine("Invalid option. Please try again.");
                Console.ReadLine();
            }
        }
    }
}