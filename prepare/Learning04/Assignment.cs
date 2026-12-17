public class Assignment
{
    // Attributes
    private string _studentName;
    private string _topic;

    // Constructor
    public Assignment(string studentName, string topic)
    {
        _studentName = studentName;
        _topic = topic;
    }

    // Getter
    public string GetStudentName()
    {
        return _studentName;
    }

    // Methods
    public string GetSummary()
    {
        return $"{_studentName} - {_topic}";
    }
}