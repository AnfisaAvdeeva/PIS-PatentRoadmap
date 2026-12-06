
using PatentRoadmap.Domain;
using PatentRoadmap.Repositories;

namespace PatentRoadmap.Services;

public class RoadmapService
{
    private readonly UserRepository _userRepository;
    private readonly RulesChecker _rulesChecker;

    public RoadmapService(UserRepository userRepository, RulesChecker rulesChecker)
    {
        _userRepository = userRepository;
        _rulesChecker = rulesChecker;
    }

    public Roadmap? CreateRoadmap()
    {
        Questionnaire? questionnaire = _userRepository.GetQuestionnaire();
        if (questionnaire is null)
            return null;

        List<Rule> fulfilledRules = _rulesChecker.CheckRules(questionnaire);
        if (fulfilledRules.Count == 0)
            return null;

        var roadmap = new Roadmap();

        foreach (Rule rule in fulfilledRules)
        {
            DateTime calculatedDate = CalculateDates(rule, questionnaire);
            var step = new Step();
            step.CreateStep(calculatedDate, questionnaire.EntryDate, rule.Message);
            roadmap.AddStep(step);
        }

        return roadmap;
    }

    public DateTime CalculateDates(Rule rule, Questionnaire questionnaire)
    {
        return questionnaire.EntryDate.AddDays(rule.DaysAfterEntry);
    }
}
