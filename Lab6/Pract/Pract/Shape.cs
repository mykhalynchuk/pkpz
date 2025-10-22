using System;
namespace Pract;

abstract class Shape
{
    private string color;

    public string Color
    {
        get => color;
        set => color = value;
    }

    public Shape(string color)
    {
        this.color = color;
    }

    public abstract double GetArea();

    public void DisplayColor()
    {
        Console.WriteLine($"Color: {Color}");
    }
}
