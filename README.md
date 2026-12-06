# CS6004NI - Week 5 Workshop: Object-Oriented Programming (C#)

This repository contains C# solutions for the **Week 5 OOP Workshop** (CS6004NI), demonstrating core Object-Oriented Programming principles across separate projects.

## Repository Structure

- **`Task 1 Encapsulation`** — `BankAccount` class with private fields, read-only `AccountNumber`, validated `Balance` (`private set`), and `Deposit` / `Withdraw` methods.
- **`Task 2 Inheritance`** — `Vehicle` base class inherited by `Car` and `Motorcycle`, demonstrating constructor chaining (`base`), method reuse (`Start`, `Stop`), and `virtual`/`override` (`DisplayInfo`).
- **`Task 3 Polymorphism`**
  - **Method Overloading:** `Printer` class with overloaded `Print()` methods.
  - **Method Overriding:** `Teacher` base class with `NepaliTeacher` and `EnglishTeacher` derived classes.
- **`Task 4 Abstraction`** — Abstract `Vehicle` class with abstract `StartEngine()` and `StopEngine()` methods, implemented by `Car` and `Bike`.

## How to Run

1. Open the solution (`.sln`) in **Visual Studio** or navigate to a task folder in the terminal.
2. Run a specific project using the .NET CLI:
   ```bash
   dotnet run --project "Task 1 Encapsulation"
