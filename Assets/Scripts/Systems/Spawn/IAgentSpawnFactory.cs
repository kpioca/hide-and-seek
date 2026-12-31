using Agents.Facade;
using Training.Lessons.Parameters;

namespace Systems.Spawn
{
    /// <summary>
    /// Готовит агентов к эпизоду: выбирает допустимые точки спавна и размещает агентов на карте.
    /// </summary>
    public interface IAgentSpawnFactory
    {
        AgentFacade SpawnSeeker(ScenarioConfiguration configuration);
    }
}
