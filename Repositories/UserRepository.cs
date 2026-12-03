using PatentRoadmap.Domain;

namespace PatentRoadmap.Repositories;

public class UserRepository
{
    private Questionnaire? _questionnaire;

    public List<Citizenship> GetCitizenships()
    {
        return Citizenship.GetCitizenshipList();
    }

    public bool SaveQuestionnaire(Questionnaire questionnaire)
    {
        _questionnaire = questionnaire;
        return true;
    }

    public Questionnaire? GetQuestionnaire()
    {
        return _questionnaire;
    }
}
