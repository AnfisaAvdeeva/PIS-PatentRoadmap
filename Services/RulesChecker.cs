using PatentRoadmap.Domain;

namespace PatentRoadmap.Services;

public class RulesChecker
{
    private readonly List<Rule> _rules = new()
    {
        new Rule(
            "Внесите авансовый платёж за первый месяц патента и сохраните банковский документ.",
            0),
        new Rule(
            "Подайте заявление и комплект документов в подразделение МВД или ПВС МВД.",
            30),
        new Rule(
            "Получите патент и проверьте правильность персональных данных.",
            45)
    };

    private List<Rule> _fulfilledRules = new();

    public List<Rule> CheckRules(Questionnaire questionnaire)
    {
        var eligibleCitizenships = Citizenship.GetCitizenshipList()
        .Where(c => c.Name != "Другие страны")
        .Select(c => c.Name)
        .ToList();

        bool citizenshipIsEligible = eligibleCitizenships.Any(name =>
            string.Equals(name, questionnaire.Citizenship.Name,
                StringComparison.OrdinalIgnoreCase));

        if (!citizenshipIsEligible ||
            questionnaire.IsHighlyQualifiedSpecialist ||
            questionnaire.IsResettlementProgramParticipant)
        {
            _fulfilledRules = new List<Rule>();
            return _fulfilledRules;
        }

        _fulfilledRules = _rules.ToList();
        return _fulfilledRules;
    }
}
