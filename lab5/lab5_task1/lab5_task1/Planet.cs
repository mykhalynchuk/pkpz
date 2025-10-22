using System;
using System.IO;

namespace lab5_task1;

public class Planet
{
    
    private string name;
    private string type;
    private double mass;             
    private double radius;           
    private double distanceFromSun;  
    private int numberOfMoons;
    private bool hasLife;

    
    public Planet()
    {
        name = "Unknown";
        type = "Unknown";
        mass = 0;
        radius = 0;
        distanceFromSun = 0;
        numberOfMoons = 0;
        hasLife = false;
    }

    
    public string Name { get => name; set => name = value; }
    public string Type { get => type; set => type = value; }
    public double Mass { get => mass; set => mass = value; }
    public double Radius { get => radius; set => radius = value; }
    public double DistanceFromSun { get => distanceFromSun; set => distanceFromSun = value; }
    public int NumberOfMoons { get => numberOfMoons; set => numberOfMoons = value; }
    public bool HasLife { get => hasLife; set => hasLife = value; }

    
    public double CalculateDensity()
    {
        if (Radius <= 0) return 0;
        return Mass / ((4.0 / 3.0) * Math.PI * Math.Pow(Radius, 3));
    }

    
    public double CalculateSurfaceGravity()
    {
        if (Radius <= 0) return 0;
        const double G = 6.674e-11; 
        return G * Mass / Math.Pow(Radius, 2);
    }

    
    public string GetInfo()
    {
        return $"Назва: {Name}\n" +
               $"Тип: {Type}\n" +
               $"Маса: {Mass:E2} кг\n" +
               $"Радіус: {Radius:E2} м\n" +
               $"Відстань від Сонця: {DistanceFromSun} км\n" +
               $"Супутників: {NumberOfMoons}\n" +
               $"Життя: {(HasLife ? "Так" : "Ні")}\n" +
               $"Густина: {CalculateDensity():E2} кг/м³\n" +
               $"Прискорення g: {CalculateSurfaceGravity():E2} м/с²";
    }

    
    public void SaveToFile(string filePath)
    {
        using StreamWriter writer = new StreamWriter(filePath);
        writer.WriteLine(GetInfo());
    }
}
