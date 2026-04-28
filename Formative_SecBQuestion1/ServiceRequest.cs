using System;

public class ServiceRequest
{
    public string RequestType;
    public int PriorityLevel;   // 1–5
    public int SeverityLevel;   // 1–10
    public int ResolutionHours;

    public Resident Resident; // linked resident

    public double GetUrgencyScore()
    {
        return PriorityLevel * SeverityLevel;
    }
}