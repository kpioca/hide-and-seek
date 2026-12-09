using Training.Lessons.Scenario.Enum;

namespace Training.Lessons.Scenario.Interface
{
    public interface IScenarioFactory
    {
        IScenario CreateScenario(ScenarioID scenarioID, ScenarioContext context);
    }
}