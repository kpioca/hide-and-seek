using Training.Lessons.Actions;
using Training.Lessons.Parameters;
using Training.Lessons.Rewards;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

namespace Training.Lessons.Scenario.Interface
{
    public interface IScenario
    {
        ScenarioConfiguration Configuration { get; }
        void CollectObservations(VectorSensor sensor);
        void WriteMask(IDiscreteActionMask mask);
        
    }
}