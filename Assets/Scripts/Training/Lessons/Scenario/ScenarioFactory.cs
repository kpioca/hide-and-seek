using Training.Lessons.Parameters;
using Training.Lessons.Parameters.Interface;
using Training.Lessons.Scenario.Enum;
using Training.Lessons.Scenario.Interface;
using Zenject;

namespace Training.Lessons.Scenario
{
    public class ScenarioFactory: IScenarioFactory
    {
        [Inject] private IScenarioConfigurationRepository _scenarioConfigurationFactory;
        
        public IScenario CreateScenario(ScenarioID scenarioID, ScenarioContext context)
        {
            return null;
        }
    }
}