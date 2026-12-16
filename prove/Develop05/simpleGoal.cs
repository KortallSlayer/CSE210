
public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _isComplete = false;
    }

    public override void RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
        }
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetDetailsString()
    {
        string status = _isComplete ? "[X]" : "[ ]";

        return $"{status} {GetName()} ({GetDescription()})";
    }

    public override string GetStringRepresentation()
{
    string name = System.Convert.ToBase64String(
        System.Text.Encoding.UTF8.GetBytes(GetName())
    );

    string description = System.Convert.ToBase64String(
        System.Text.Encoding.UTF8.GetBytes(GetDescription())
    );

    return $"SimpleGoal|{name}|{description}|{GetPoints()}|{_isComplete}";
}