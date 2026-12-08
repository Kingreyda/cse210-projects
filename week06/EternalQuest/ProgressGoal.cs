using System;

public class ProgressGoal : Goal
{
    private double _currentProgress;
    private double _targetProgress;
    private string _unit;
    private int _bonus;

    public ProgressGoal(string name, string description, int pointsPerUnit, double targetProgress, string unit, int bonus)
        : base(name, description, pointsPerUnit)
    {
        _currentProgress = 0;
        _targetProgress = targetProgress;
        _unit = unit;
        _bonus = bonus;
    }

    public ProgressGoal(string name, string description, int pointsPerUnit, double targetProgress, string unit, int bonus, double currentProgress)
        : base(name, description, pointsPerUnit)
    {
        _targetProgress = targetProgress;
        _unit = unit;
        _bonus = bonus;
        _currentProgress = currentProgress;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            Console.WriteLine("You have already completed this progress goal!");
            return 0;
        }

        Console.Write($"How many {_unit} did you complete? ");
        double amount;
        while (!double.TryParse(Console.ReadLine(), out amount) || amount <= 0)
        {
            Console.Write($"Please enter a valid positive number of {_unit}: ");
        }

        double previous = _currentProgress;
        _currentProgress = Math.Min(_targetProgress, _currentProgress + amount);
        double countedProgress = _currentProgress - previous;

        int earned = (int)Math.Round(countedProgress * GetPoints());

        if (IsComplete())
        {
            earned += _bonus;
            Console.WriteLine($"Target reached! You earned a completion bonus of {_bonus} points!");
        }

        return earned;
    }

    public override bool IsComplete()
    {
        return _currentProgress >= _targetProgress;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Progress: {_currentProgress}/{_targetProgress} {_unit}";
    }

    public override string GetStringRepresentation()
    {
        return $"ProgressGoal:{GetShortName()}|{GetDescription()}|{GetPoints()}|{_targetProgress}|{_unit}|{_bonus}|{_currentProgress}";
    }
}
