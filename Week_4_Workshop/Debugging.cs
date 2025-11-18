using System;

public class Debugging
{
    // Method to perform percentage calculation (incorrect version for debugging)
    public double CalculateIncorrect(int marks, int total)
    {
        // Integer division problem
        return marks / total * 100;
    }

    // Method to perform percentage calculation (correct version)
    public double CalculateCorrect(int marks, int total)
    {
        // Correct: cast to double to force floating-point division
        return (double)marks / total * 100;
    }
}
