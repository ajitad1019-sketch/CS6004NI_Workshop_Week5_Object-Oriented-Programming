using System;

public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started with push-button ignition.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine turned off.");
    }
}