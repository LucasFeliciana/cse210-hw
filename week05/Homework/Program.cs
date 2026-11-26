using System;
class Program
{
    static void Main(string[] args)
    {
        Assignment a1 = new Assignment("Lucas Feliciana", "Multiplication");
        Console.WriteLine(a1.GetSummary());

        MathAssignment a2 = new MathAssignment("Jaqueline Stefani", "Fractions", "7.3", "8-19");
        Console.WriteLine(a2.GetSummary());
        Console.WriteLine(a2.GetHomeworkList());

        WritingAssignment a3 = new WritingAssignment("Mauro Medeiros", "Brazilian History", "The discovery of Brazil");
        Console.WriteLine(a3.GetSummary());
        Console.WriteLine(a3.GetWritingInformation());
    }
}