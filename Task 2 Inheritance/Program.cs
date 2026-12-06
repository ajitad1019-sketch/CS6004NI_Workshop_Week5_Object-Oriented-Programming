using System;

Car car = new Car("Toyota", 180, 5);
Motorcycle motorcycle = new Motorcycle("Yamaha", 140, false);

car.Start();
car.DisplayInfo();
car.Stop();

Console.WriteLine();

motorcycle.Start();
motorcycle.DisplayInfo();
motorcycle.Stop();