using System;

public class Running : Activity
{
    private double _distance;

    public Running(string date, int duration,
        double distance)
        : base(date, duration, "Running")
    {
        if (distance <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(distance));
        }

        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        return (_distance / GetDuration()) * 60;
    }

    public override double GetPace()
    {
        return GetDuration() / _distance;
    }
}