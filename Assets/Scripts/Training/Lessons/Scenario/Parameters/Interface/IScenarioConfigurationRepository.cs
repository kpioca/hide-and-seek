using Training.Lessons.Scenario.Enum;

namespace Training.Lessons.Parameters.Interface
{
    /// <summary>
    ///
    /// </summary>
    public interface IScenarioConfigurationRepository
    {
        ScenarioConfiguration Get(ScenarioID scenarioID);
        bool TryGet(ScenarioID scenarioID, out ScenarioConfiguration configuration);
    }
}
