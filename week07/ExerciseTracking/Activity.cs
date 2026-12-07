using System;

public abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public int GetMinutes()
    {
        return _minutes;
    }

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public virtual string GetSummary()
    {
        return _date.ToString("dd MMM yyyy") + " " +
               GetType().Name + " (" + _minutes + " min) - " +
               "Distance: " + GetDistance().ToString("F2") +
               " miles, Speed: " + GetSpeed().ToString("F2") +
               " mph, Pace: " + GetPace().ToString("F2") +
               " min per mile";
    }
}