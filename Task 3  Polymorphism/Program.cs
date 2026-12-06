using System;

// --- Task 3A: Printer (Method Overloading) ---
Printer printer = new Printer();
printer.Print("Hello OOP!");
printer.Print(42);
printer.Print("Repeat this line", 3);

Console.WriteLine();

// --- Task 3B: Teacher (Method Overriding) ---
Teacher nepaliTeacher = new NepaliTeacher("Aarav");
Teacher englishTeacher = new EnglishTeacher("Sarah");

nepaliTeacher.Teaching();
nepaliTeacher.SalaryInfo();

Console.WriteLine();

englishTeacher.Teaching();
englishTeacher.SalaryInfo();