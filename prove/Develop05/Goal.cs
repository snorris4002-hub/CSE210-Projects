using System;

public abstract class Goal
{
    protected string title;
    protected string description;
    private int points;

    public void Display() { }

    public abstract void Save();
    public abstract void Load();
}