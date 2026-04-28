using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Resident> residents = new List<Resident>();
        UtilitiesManager manager = new UtilitiesManager();

        // 1. Add Residents
        Console.Write("Enter number of residents: ");
        int resCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < resCount; i++)
        {
            Resident r = new Resident();

            Console.Write("\nName: ");
            r.Name = Console.ReadLine();

            Console.Write("Address: ");
            r.Address = Console.ReadLine();

            Console.Write("Account Number: ");
            r.AccountNumber = Console.ReadLine();

            Console.Write("Monthly Usage: ");
            r.MonthlyUsage = double.Parse(Console.ReadLine());

            residents.Add(r);
        }

        // 2. Add Requests
        Console.Write("\nEnter number of service requests: ");
        int reqCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < reqCount; i++)
        {
            ServiceRequest sr = new ServiceRequest();

            Console.WriteLine("\nSelect Resident (index):");
            for (int j = 0; j < residents.Count; j++)
            {
                Console.WriteLine($"{j}. {residents[j].Name}");
            }

            int choice = int.Parse(Console.ReadLine());
            sr.Resident = residents[choice];

            Console.Write("Request Type: ");
            sr.RequestType = Console.ReadLine();

            Console.Write("Priority (1-5): ");
            sr.PriorityLevel = int.Parse(Console.ReadLine());

            Console.Write("Severity (1-10): ");
            sr.SeverityLevel = int.Parse(Console.ReadLine());

            Console.Write("Resolution Hours: ");
            sr.ResolutionHours = int.Parse(Console.ReadLine());

            manager.AddRequest(sr);
        }

        // 3. Show Requests
        manager.ShowRequests();

        // 4. Process Requests
        List<ServiceRequest> resolved = new List<ServiceRequest>();

        while (manager.requests.Count > 0)
        {
            Console.Write("\nSelect request to process (index): ");
            int index = int.Parse(Console.ReadLine());

            ServiceRequest sr = manager.requests[index];

            Console.WriteLine("\n--- Processing Request ---");
            Console.WriteLine("Resident: " + sr.Resident.Name);
            Console.WriteLine("Type: " + sr.RequestType);
            Console.WriteLine("Urgency: " + sr.GetUrgencyScore());

            resolved.Add(sr);
            manager.requests.RemoveAt(index);

            manager.ShowRequests();
        }

        // 5. Summary
        Console.WriteLine("\n=== SUMMARY ===");

        double highest = 0;
        ServiceRequest highestReq = null;

        foreach (var r in resolved)
        {
            double urgency = r.GetUrgencyScore();

            Console.WriteLine($"{r.RequestType} | {r.Resident.Name} | Urgency: {urgency}");

            if (urgency > highest)
            {
                highest = urgency;
                highestReq = r;
            }
        }

        Console.WriteLine("\nHighest Urgency Request:");
        Console.WriteLine(highestReq.RequestType + " (" + highest + ")");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}