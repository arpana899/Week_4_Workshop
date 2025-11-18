using System;

// Enum for DayType
public enum DayType
{
    Weekday,
    Weekend
}

// Record for Book
public record Book(string title, string author, double price);
