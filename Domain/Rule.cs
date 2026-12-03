namespace PatentRoadmap.Domain;

public class Rule
{
    public string Message { get; set; }
    public int DaysAfterEntry { get; set; }

    public Rule(string message, int daysAfterEntry)
    {
        Message = message;
        DaysAfterEntry = daysAfterEntry;
    }
}
