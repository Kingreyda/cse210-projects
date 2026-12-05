// Exceeding Requirements:
// 1. Added a 4th activity class (GratitudeActivity) that inherits from Activity.
// 2. Added a session activity log (Menu Option 5) that tracks how many times each activity was completed and total mindfulness seconds.
// 3. Implemented non-repeating random selection for prompts and reflection questions so every item in a list is used before any repeat occurs.

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, int> activityCounts = new Dictionary<string, int>
        {
            { "Breathing Activity", 0 },
            { "Reflecting Activity", 0 },
            { "Listing Activity", 0 },
            { "Gratitude Journaling Activity", 0 }
        };
        int totalSeconds = 0;

        // Reuse instances so non-repeating prompt pools persist across the session
        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();
        GratitudeActivity gratitude = new GratitudeActivity();

        string choice = "";

        while (choice != "6")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Start gratitude journaling activity");
            Console.WriteLine("  5. View session activity log");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    breathing.Run();
                    activityCounts[breathing.GetName()]++;
                    totalSeconds += breathing.GetDuration();
                    break;

                case "2":
                    reflecting.Run();
                    activityCounts[reflecting.GetName()]++;
                    totalSeconds += reflecting.GetDuration();
                    break;

                case "3":
                    listing.Run();
                    activityCounts[listing.GetName()]++;
                    totalSeconds += listing.GetDuration();
                    break;

                case "4":
                    gratitude.Run();
                    activityCounts[gratitude.GetName()]++;
                    totalSeconds += gratitude.GetDuration();
                    break;

                case "5":
                    Console.Clear();
                    Console.WriteLine("=== Session Mindfulness Log ===");
                    foreach (var item in activityCounts)
                    {
                        Console.WriteLine($"  {item.Key}: {item.Value} time(s)");
                    }
                    Console.WriteLine($"  Total Mindfulness Time: {totalSeconds} seconds");
                    Console.WriteLine("\nPress Enter to return to the menu...");
                    Console.ReadLine();
                    break;

                case "6":
                    Console.WriteLine("Thank you for practicing mindfulness today. Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
