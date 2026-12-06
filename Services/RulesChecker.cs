using PatentRoadmap.Domain;

namespace PatentRoadmap.Services;

public class RulesChecker
{
    private readonly List<Rule> _rules = new()
    {
        new Rule(
            0,
            "Внесите авансовый платёж за первый месяц патента и сохраните банковский документ.",
            questionnaire =>
                (questionnaire.Citizenship.Name == "Азербайджан" ||
                questionnaire.Citizenship.Name == "Таджикистан" ||
                questionnaire.Citizenship.Name == "Узбекистан" ||
                questionnaire.Citizenship.Name == "Молдова" ||
                questionnaire.Citizenship.Name == "Украина") &&
                !questionnaire.IsResettlementProgramParticipant
        ),

        new Rule(
            30,
            "Подайте заявление и комплект документов в подразделение МВД по вопросам миграции.",
            questionnaire =>
                (questionnaire.Citizenship.Name == "Азербайджан" ||
                questionnaire.Citizenship.Name == "Таджикистан" ||
                questionnaire.Citizenship.Name == "Узбекистан" ||
                questionnaire.Citizenship.Name == "Молдова" ||
                questionnaire.Citizenship.Name == "Украина") &&
                !questionnaire.IsResettlementProgramParticipant
        ),

        new Rule(
            45,
            "Получите патент и проверьте правильность персональных данных.",
            questionnaire =>
                (questionnaire.Citizenship.Name == "Азербайджан" ||
                questionnaire.Citizenship.Name == "Таджикистан" ||
                questionnaire.Citizenship.Name == "Узбекистан" ||
                questionnaire.Citizenship.Name == "Молдова" ||
                questionnaire.Citizenship.Name == "Украина") &&
                !questionnaire.IsResettlementProgramParticipant &&
                !questionnaire.IsHighlyQualifiedSpecialist
        )
    };

    public List<Rule> CheckRules(Questionnaire questionnaire)
    {
        return _rules
            .Where(rule => rule.Condition(questionnaire))
            .ToList();
    }
}