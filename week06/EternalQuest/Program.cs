// Exceeding Requirements:
// 1. Added a Leveling and Rank Title system that promotes the user as their score increases and celebrates level-ups.
// 2. Added a NegativeGoal class to help break bad habits by deducting points when a slip-up is recorded.
// 3. Added a ProgressGoal class to track incremental progress toward large milestones (with unit tracking and a completion bonus).

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
