using System;

public class Vehicle
{
    public string Brand { get; set; }
    public double Speed { get; set; }

    public Vehicle(string brand, double speed)
    {
        Brand = brand;
        Speed = speed;
    }

    public void Start()
    {
        Console.WriteLine($"{Brand} vehicle started.");
    }

    public void Stop()
    {
        Console.WriteLine($"{Brand} vehicle stopped.");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
    }
}