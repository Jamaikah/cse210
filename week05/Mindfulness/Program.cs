using System;

class Program
{
    static void Main(string[] args)
    {
        // I added this thing from the ideas given, keeping a log of how many times activities were performed.
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;


        bool program = true;

        while (program)
        {
            // I also added a welcome message for the menu.
            Console.WriteLine("Hello! Welcome to Mindfulness Program!");
            Console.WriteLine();

            Console.WriteLine("Menu Options:\n  1. Start Breathing Activity\n  2. Start Reflecting Activity\n  3. Start Listing Activity\n  4. Quit");
            Console.Write("Select a choice from the menu: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                BreathingActivity breathingActivity = new BreathingActivity();
                breathingActivity.Run();
                breathingCount++;
            }

            else if (choice == 2)
            {
                ReflectingActivity reflectingActivity = new ReflectingActivity();
                reflectingActivity.Run();
                reflectingCount++;
            }

            else if (choice == 3)
            {
                ListingActivity listingActivity = new ListingActivity();
                listingActivity.Run();
                listingCount++;
            }

            else if (choice == 4)
            {
                Console.Clear();
                Console.WriteLine("Activity log for this session:");
                Console.WriteLine($"   Breathing Activity: {breathingCount} time(s)");
                Console.WriteLine($"   Reflecting Activity: {reflectingCount} time(s)");
                Console.WriteLine($"   Listing Activity: {listingCount} time(s)");
                Console.WriteLine();

                Console.WriteLine("Thank you for using the Mindfulness Program!");
                break;
            }
        }
    }
}