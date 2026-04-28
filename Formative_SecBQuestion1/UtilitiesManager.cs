using System;
using System.Collections.Generic;

public class UtilitiesManager
{
    public List<ServiceRequest> requests = new List<ServiceRequest>();

    public void AddRequest(ServiceRequest request)
    {
        requests.Add(request);
    }

    public void ShowRequests()
    {
        Console.WriteLine("\n--- Pending Requests ---");

        for (int i = 0; i < requests.Count; i++)
        {
            Console.WriteLine($"{i}. {requests[i].RequestType} | Urgency: {requests[i].GetUrgencyScore()}");
        }
    }
}