using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
               "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.Write("Breathe in...");
            int breatheInTime = Math.Min(4, (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds));
            if (breatheInTime > 0)
            {
                ShowCountDown(breatheInTime);
            }
            Console.WriteLine();

            if (DateTime.Now >= endTime) break;

            Console.Write("Now breathe out...");
            int breatheOutTime = Math.Min(6, (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds));
            if (breatheOutTime > 0)
            {
                ShowCountDown(breatheOutTime);
            }
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}
