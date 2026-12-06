using System;

public class Teacher
{
    public string Name { get; set; }

    public Teacher(string name)
    {
        Name = name;
    }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // In C#, non-virtual methods cannot be overridden by child classes.
    // (The 'sealed' keyword is used when sealing an already-overridden virtual method.)
    public void SalaryInfo()
    {
        Console.WriteLine($"{Name}: Salary info is confidential and managed by HR.");
    }
}