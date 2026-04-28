using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====");

        // asking for Users name
        Console.Write("Hello user, what is your name? ");
        string name = Console.ReadLine();

        Console.WriteLine("Welcome " + name + "!");

        
        double balance = GetValidNumber("Enter account balance: ");

        
        double withdrawal = GetValidNumber("Enter withdrawal amount: ");

        // Check if money enough money
        if (withdrawal > balance)
        {
            Console.WriteLine("\nInsufficient funds!");
        }
        else
        {
            balance = balance - withdrawal;

            Console.WriteLine("\nWithdrawal successful!");
            Console.WriteLine("Updated Balance: " + balance.ToString("F2"));
            Console.WriteLine("Transaction Time: " + DateTime.Now);
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    // while loop
    static double GetValidNumber(string message)
    {
        double number;

        while (true)
        {
            Console.Write(message);

            if (double.TryParse(Console.ReadLine(), out number))
            {
                return number;
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a number.");
            }
        }
    }
}
