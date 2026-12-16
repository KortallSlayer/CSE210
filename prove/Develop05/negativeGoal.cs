
public class NegativeGoal : Goal
{
    private int _timesRecorded;

    public NegativeGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _timesRecorded = 0;
    }

    public override int RecordEvent()
    {
        _timesRecorded++;

        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[ ] {GetName()} ({GetDescription()}) -- Recorded {_timesRecorded} times (Penalty: {GetPoints()} points)";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal|{Encode(GetName())}|{Encode(GetDescription())}|{GetPoints()}|{_timesRecorded}";
    }

    private string Encode(string value)
    {
        return System.Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(value)
        );
    }
}
