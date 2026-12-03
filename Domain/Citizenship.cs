namespace PatentRoadmap.Domain;

public class Citizenship
{
    public string Name { get; set; }

    private static readonly List<Citizenship> _citizenshipList = new()
    {
        new Citizenship("Азербайджан"),
        new Citizenship("Таджикистан"),
        new Citizenship("Узбекистан"),
        new Citizenship("Молдова"),
        new Citizenship("Украина"),
        new Citizenship("Другие страны")
    };

    public Citizenship(string name)
    {
        Name = name;
    }

    public static List<Citizenship> GetCitizenshipList()
    {
        return _citizenshipList.ToList();
    }

    public override string ToString() => Name;
}
