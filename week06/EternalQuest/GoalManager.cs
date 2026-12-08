using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Keep striving on your Eternal Quest! Goodbye.");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select 1-6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        string title = GetRankTitle(level);
        Console.WriteLine($"You have {_score} points. | Level {level} ({title})");
    }

    private int GetLevel()
    {
        return Math.Max(1, (_score / 1000) + 1);
    }

    private string GetRankTitle(int level)
    {
        if (level >= 10) return "Eternal Champion";
        if (level >= 7) return "Master Guardian";
        if (level >= 5) return "Valiant Disciple";
        if (level >= 3) return "Disciplined Apprentice";
        return "Novice Seeker";
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine();
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals created yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Habit Breaker)");
        Console.WriteLine("  5. Progress Goal (Incremental Milestone)");
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        if (typeChoice == "1")
        {
            int points = PromptInt("What is the amount of points associated with this goal? ");
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (typeChoice == "2")
        {
            int points = PromptInt("What is the amount of points associated with this goal? ");
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (typeChoice == "3")
        {
            int points = PromptInt("What is the amount of points associated with this goal? ");
            int target = PromptInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = PromptInt("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else if (typeChoice == "4")
        {
            int penalty = PromptInt("How many points should be deducted when this habit occurs? ");
            _goals.Add(new NegativeGoal(name, description, penalty));
        }
        else if (typeChoice == "5")
        {
            Console.Write("What unit are you measuring (e.g., miles, pages, dollars)? ");
            string unit = Console.ReadLine();
            double targetProgress = PromptDouble($"What is your total target in {unit}? ");
            int pointsPerUnit = PromptInt($"How many points do you earn per {unit}? ");
            int bonus = PromptInt("What is the completion bonus when you reach the full target? ");
            _goals.Add(new ProgressGoal(name, description, pointsPerUnit, targetProgress, unit, bonus));
        }
        else
        {
            Console.WriteLine("Invalid goal type selected.");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record.");
            return;
        }

        Console.WriteLine();
        ListGoalNames();
        int goalIndex = PromptInt("Which goal did you accomplish? ") - 1;

        if (goalIndex < 0 || goalIndex >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int oldLevel = GetLevel();
        int pointsDelta = _goals[goalIndex].RecordEvent();
        _score = Math.Max(0, _score + pointsDelta);
        int newLevel = GetLevel();

        if (pointsDelta > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {pointsDelta} points!");
        }
        Console.WriteLine($"You now have {_score} points.");

        if (newLevel > oldLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You are now Level {newLevel}: {GetRankTitle(newLevel)}! ***");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved successfully.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();

        if (lines.Length > 0)
        {
            _score = int.Parse(lines[0]);
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string[] typeAndData = lines[i].Split(':', 2);
            string goalType = typeAndData[0];
            string[] parts = typeAndData[1].Split('|');

            if (goalType == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]), bool.Parse(parts[3])));
            }
            else if (goalType == "EternalGoal")
            {
                _goals.Add(new EternalGoal(parts[0], parts[1], int.Parse(parts[2])));
            }
            else if (goalType == "ChecklistGoal")
            {
                _goals.Add(new ChecklistGoal(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5])));
            }
            else if (goalType == "NegativeGoal")
            {
                _goals.Add(new NegativeGoal(parts[0], parts[1], int.Parse(parts[2])));
            }
            else if (goalType == "ProgressGoal")
            {
                _goals.Add(new ProgressGoal(parts[0], parts[1], int.Parse(parts[2]), double.Parse(parts[3]), parts[4], int.Parse(parts[5]), double.Parse(parts[6])));
            }
        }

        Console.WriteLine("Goals loaded successfully.");
    }

    private int PromptInt(string prompt)
    {
        Console.Write(prompt);
        int value;
        while (!int.TryParse(Console.ReadLine(), out value) || value < 0)
        {
            Console.Write("Please enter a valid whole number: ");
        }
        return value;
    }

    private double PromptDouble(string prompt)
    {
        Console.Write(prompt);
        double value;
        while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
        {
            Console.Write("Please enter a valid positive number: ");
        }
        return value;
    }
}
