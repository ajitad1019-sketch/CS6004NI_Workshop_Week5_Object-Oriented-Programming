using System;

public class Car : Vehicle
{
    private int seats;

    public Car(string brand, double speed, int seats) : base(brand, speed)
    {
        this.seats = seats;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Seats: {seats}");
    }
}