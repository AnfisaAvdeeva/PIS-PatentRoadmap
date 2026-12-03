using PatentRoadmap.Domain;
using PatentRoadmap.Services;

namespace PatentRoadmap.Controllers;

public class RoadmapController
{
    private readonly RoadmapService _roadmapService;

    public RoadmapController(RoadmapService roadmapService)
    {
        _roadmapService = roadmapService;
    }

    public Roadmap? OpenRoadmap()
    {
        return _roadmapService.CreateRoadmap();
    }
}
