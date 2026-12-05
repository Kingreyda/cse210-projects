using System;
using System.Collections.Generic;

public class GratitudeActivity : Activity
{
    private List<string> _focusAreas;
    private Random _random = new Random();

    public GratitudeActivity()
        : base("Gratitude Journaling Activity",
               "This activity will help you cultivate daily gratitude by pausing to notice simple blessings around you right now.")
    {
        _focusAreas = new List<string>
        {
            "Something small in your environment right now that brings comfort",
            "A recent challenge that helped you grow stronger",
            "A person whose kindness made a difference in your life",
            "An ability, talent, or opportunity you are thankful to have today"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        string focus = _focusAreas[_random.Next(_focusAreas.Count)];
        Console.WriteLine();
        Console.WriteLine($"Focus area: --- {focus} ---");
        Console.Write("Take a quiet moment to think... ");
        ShowCountDown(5);
        Console.WriteLine();
        Console.WriteLine("Write your gratitude thoughts below until time expires:");

        DateTime endTime = DateTime.Now.AddSeconds(_duration);
        int entries = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write("* I am grateful for: ");
            string entry = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(entry))
            {
                entries++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You recorded {entries} gratitude reflection(s). Hold onto that peace!");

        DisplayEndingMessage();
    }
}
