using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment assignment1 = new Assignment("John Cena", "Solar System");
        Console.WriteLine(assignment1.GetSummary());

        MathAssignment assignment2 = new MathAssignment("Section 1.7", "Problems 1-5", "Lebron James", "Derivatives");
        Console.WriteLine(assignment2.GetSummary());
        Console.WriteLine(assignment2.GetHomeworkList());

        WritingAssignment assignment3 = new WritingAssignment("The Greatest 3-Pointer in NBA History", "Ji", "Sports Entertainment");
        Console.WriteLine(assignment3.GetWritingInformation());

    }
}