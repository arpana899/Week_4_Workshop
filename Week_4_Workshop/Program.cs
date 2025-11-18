using MyCalculatorApp;
using System;
using System.Numerics;

class Program
{
    static void Main(string[] args)
    {
        // Create two objects of Student
        Student student1 = new Student();
        Student student2 = new Student();

        // Assign values to instance fields for student1
        student1.Name = "Arpana";
        student1.Age = 20;
        student1.Grade = "A";

        // Assign values to instance fields for student2
        student2.Name = "Aman";
        student2.Age = 21;
        student2.Grade = "B";

        // Display field values for student1
        Console.WriteLine("Student 1:");
        Console.WriteLine("Name: " + student1.Name);
        Console.WriteLine("Age: " + student1.Age);
        Console.WriteLine("Grade: " + student1.Grade);
        Console.WriteLine("School: " + Student.School); // Static field

        Console.WriteLine();

        // Display field values for student2
        Console.WriteLine("Student 2:");
        Console.WriteLine("Name: " + student2.Name);
        Console.WriteLine("Age: " + student2.Age);
        Console.WriteLine("Grade: " + student2.Grade);
        Console.WriteLine("School: " + Student.School); // Static field


        // ====== Calculator Part ======
        Calculator calc = new Calculator();
        calc.PrintWelcome();

        Console.WriteLine("Sum: " + calc.Add(10, 20));
        Console.WriteLine("Product (5*3): " + calc.Multiply(5, 3));
        Console.WriteLine("Product (7*default 1): " + calc.Multiply(7));


        // --- ParameterDemo Part ---
        ParameterDemo demo = new ParameterDemo();

        int myNumber = 5;
        Console.WriteLine("Original number: " + myNumber);
        demo.Increase(ref myNumber);
        Console.WriteLine("After Increase(ref): " + myNumber);

        string fullName;
        demo.GetFullName(out fullName);
        Console.WriteLine("Full Name: " + fullName);

        int total = demo.SumAll(1, 2, 3, 4, 5);
        Console.WriteLine("Sum of all numbers: " + total);


        // --- Player Part ---
        // Object using default constructor
        Player player1 = new Player();
        player1.playerName = "DefaultPlayer";
        player1.level = 1;
        player1.health = 100;

        // Object using parameterized constructor
        Player player2 = new Player("Hero", 5, 250);

        // Display values of player1
        Console.WriteLine("Player 1 (Default Constructor):");
        Console.WriteLine($"Name: {player1.playerName}, Level: {player1.level}, Health: {player1.health}");

        // Display values of player2
        Console.WriteLine("Player 2 (Parameterized Constructor):");
        Console.WriteLine($"Name: {player2.playerName}, Level: {player2.level}, Health: {player2.health}");


        // --- Enum + Record Part ---
        Console.Write("Enter a day (e.g., Sunday): ");
        string inputDay = Console.ReadLine().Trim();

        DayType dayType = (inputDay.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                           inputDay.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
                           ? DayType.Weekend
                           : DayType.Weekday;

        Console.WriteLine($"It is: {dayType}");

        Console.WriteLine();

        Book book1 = new Book("C# Programming", "Arpana Pokhrel", 450.50);
        Book book2 = book1 with { title = "Advanced C#", price = 550.75 };

        Console.WriteLine("First Book Object:");
        Console.WriteLine(book1);

        var (title, author, price) = book2;
        Console.WriteLine("\nSecond Book Object Deconstructed:");
        Console.WriteLine($"Title: {title}, Author: {author}, Price: {price}");


        // ---------------- Debugging (Percentage) Part ----------------
        Console.WriteLine("\n--- Debugging Example: Percentage Calculation ---");

        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total: ");
        string totalInput = Console.ReadLine();

        int marks, totalMarks;
        if (!int.TryParse(marksInput, out marks) || !int.TryParse(totalInput, out totalMarks))
        {
            Console.WriteLine("Invalid input! Please enter integers.");
            return;
        }

        //  Incorrect calculation (integer division)
        double wrongPercentage = marks / totalMarks * 100;
        Console.WriteLine("Incorrect Percentage (debugging example) = " + wrongPercentage + "%");

        // Correct calculation (cast to double)
        double correctPercentage = (double)marks / totalMarks * 100;
        Console.WriteLine("Correct Percentage = " + correctPercentage + "%");

        /*
         Explanation:
          The incorrect output occurs because marks / totalMarks is integer division.
         Example: 45 / 50 = 0 → 0 * 100 = 0%
         Casting marks to double forces floating-point division: (double)marks / totalMarks = 0.9 → 0.9 * 100 = 90%
        */
    }
}
