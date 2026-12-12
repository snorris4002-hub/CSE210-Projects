using System;

public abstract class Activity
{
    private string _date;
    private int _duration;
    private string _activityType;

    protected Activity(string date, int duration,
        string activityType)
    {
        if (duration <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(duration));
        }

        _date = date;
        _duration = duration;
        _activityType = activityType;
    }

    protected int GetDuration()
    {
        return _duration;
    }

    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }

    public string GetSummary()
    {
        return $"{_date} {_activityType} " +
               $"({_duration} min) - " +
               $"Distance: {GetDistance():F2} km, " +
               $"Speed: {GetSpeed():F2} kph, " +
               $"Pace: {GetPace():F2} min per km";
    }
}