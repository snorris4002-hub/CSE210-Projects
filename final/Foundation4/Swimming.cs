using System;

public class Swimming : Activity
{
    private int _laps;

    public Swimming(string date, int duration,
        int laps)
        : base(date, duration, "Swimming")
    {
        if (laps <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(laps));
        }

        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 50.0 / 1000;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetDuration()) * 60;
    }

    public override double GetPace()
    {
        return GetDuration() / GetDistance();
    }
}