using System;

public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int penaltyPoints)
        : base(name, description, Math.Abs(penaltyPoints))
    {
    }

    public override int RecordEvent()
    {
        Console.WriteLine($"Slip-up recorded. Stay strong next time! (-{GetPoints()} points)");
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetShortName()} ({GetDescription()}) -- Penalty: -{GetPoints()} pts";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetShortName()}|{GetDescription()}|{GetPoints()}";
    }
}
