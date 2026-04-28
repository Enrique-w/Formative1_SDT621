using System;

class Program
{
    static void Main()
    {
        // Asks for the student name
        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        // Getting marks
        double mark1 = GetMark("Enter mark for Subject 1: ");
        double mark2 = GetMark("Enter mark for Subject 2: ");
        double mark3 = GetMark("Enter mark for Subject 3: ");

        // Calculations
        double total = mark1 + mark2 + mark3;
        double average = total / 3;

        // cHecking for a Pass or Fail
        string result;
        if (average >= 50)
            result = "PASS";
        else
            result = "FAIL";

        // Output
        Console.WriteLine("\n===== STUDENT RESULTS =====");
        Console.WriteLine("Student Name: " + name);
        Console.WriteLine("Total Marks: " + total);
        Console.WriteLine("Average Marks: " + average.ToString("F1"));
        Console.WriteLine("Result: " + result);
        Console.WriteLine("Result Issued At: " + DateTime.Now);

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    // while loop method
    static double GetMark(string message)
    {
        double mark;

        while (true)
        {
            Console.Write(message);

            if (double.TryParse(Console.ReadLine(), out mark))
            {
                return mark; // valid number
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a number.");
            }
        }
    }
}