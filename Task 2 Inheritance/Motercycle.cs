using System;

public class Motorcycle : Vehicle
{
    private bool hasSidecar;

    public Motorcycle(string brand, double speed, bool hasSidecar) : base(brand, speed)
    {
        this.hasSidecar = hasSidecar;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has Sidecar: {(hasSidecar ? "Yes" : "No")}");
    }
}