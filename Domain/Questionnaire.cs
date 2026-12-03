namespace PatentRoadmap.Domain;

public class Questionnaire
{
    public string Name { get; set; } = string.Empty;
    public Citizenship Citizenship { get; set; } = new("Не указано");
    public DateTime EntryDate { get; set; }
    public bool IsHighlyQualifiedSpecialist { get; set; }
    public bool IsResettlementProgramParticipant { get; set; }
}
