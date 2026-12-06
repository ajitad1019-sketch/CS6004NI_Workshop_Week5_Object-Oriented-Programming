using System;

public class EnglishTeacher : Teacher
{
    public EnglishTeacher(string name) : base(name) { }
    // No Teaching() override needed — inherits "Teacher teaches in English"
}