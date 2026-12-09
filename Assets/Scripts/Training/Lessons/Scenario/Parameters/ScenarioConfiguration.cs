using Training.Generation.Model;
using Training.Generation.Spawn_Place_Selector;

namespace Training.Lessons.Parameters
{
    public class ScenarioConfiguration
    {
        public AgentParameters AgentParameters { get; }
        public MapGenerationSettings MapGenerationSettings { get; }
        public SpawnRoomSettings SpawnRoomSettings { get; }
        
        public float DurationScenario { get; set; }
    }
}