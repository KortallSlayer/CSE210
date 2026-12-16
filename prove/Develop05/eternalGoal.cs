
public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        return GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[ ] {GetName()} ({GetDescription()})";
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal|{Encode(GetName())}|{Encode(GetDescription())}|{GetPoints()}";
    }

    private string Encode(string value)
    {
        return System.Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(value)
        );
    }
}
