namespace PatentRoadmap.Domain;

public class Roadmap
{
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public List<Step> Steps { get; } = new();

    public void AddStep(Step step)
    {
        Steps.Add(step);
    }
}
