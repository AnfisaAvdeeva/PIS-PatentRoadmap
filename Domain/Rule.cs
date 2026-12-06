namespace PatentRoadmap.Domain;

public class Rule
{
    public int DaysAfterEntry { get; set; }
    public string Message { get; set; }
    public Func<Questionnaire, bool> Condition { get; set; }

    public Rule(
        int daysAfterEntry,
        string message,
        Func<Questionnaire, bool> condition)
    {
        DaysAfterEntry = daysAfterEntry;
        Message = message;
        Condition = condition;
    }
}
