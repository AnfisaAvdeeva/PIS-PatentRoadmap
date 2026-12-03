using PatentRoadmap.Domain;
using PatentRoadmap.Repositories;

namespace PatentRoadmap.Services;

public class QuestionnaireService
{
    private readonly UserRepository _userRepository;

    public QuestionnaireService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public List<Citizenship> DisplayQuestionnaire()
    {
        return _userRepository.GetCitizenships();
    }

    public bool ValidateQuestionnaire(
        string name,
        Citizenship citizenship,
        DateTime entryDate,
        bool isHighlyQualifiedSpecialist,
        bool isResettlementProgramParticipant)
    {
        if (string.IsNullOrWhiteSpace(name) || citizenship is null ||
            string.IsNullOrWhiteSpace(citizenship.Name))
            return false;

        if (!ValidateEntryDate(entryDate))
            return false;

        var questionnaire = new Questionnaire
        {
            Name = name.Trim(),
            Citizenship = citizenship,
            EntryDate = entryDate.Date,
            IsHighlyQualifiedSpecialist = isHighlyQualifiedSpecialist,
            IsResettlementProgramParticipant = isResettlementProgramParticipant
        };

        return _userRepository.SaveQuestionnaire(questionnaire);
    }

    public bool ValidateEntryDate(DateTime entryDate)
    {
        DateTime today = DateTime.Today;
        return entryDate.Date >= today.AddYears(-5) &&
               entryDate.Date <= today.AddYears(5);
    }
}
