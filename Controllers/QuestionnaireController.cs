using PatentRoadmap.Domain;
using PatentRoadmap.Services;

namespace PatentRoadmap.Controllers;

public class QuestionnaireController
{
    private readonly QuestionnaireService _questionnaireService;

    public QuestionnaireController(QuestionnaireService questionnaireService)
    {
        _questionnaireService = questionnaireService;
    }

    public List<Citizenship> DisplayQuestionnaire()
    {
        return _questionnaireService.DisplayQuestionnaire();
    }

    public bool SubmitQuestionnaire(
        string name,
        Citizenship citizenship,
        DateTime entryDate,
        bool isHighlyQualifiedSpecialist,
        bool isResettlementProgramParticipant)
    {
        return _questionnaireService.ValidateQuestionnaire(
            name, citizenship, entryDate,
            isHighlyQualifiedSpecialist, isResettlementProgramParticipant);
    }
}
