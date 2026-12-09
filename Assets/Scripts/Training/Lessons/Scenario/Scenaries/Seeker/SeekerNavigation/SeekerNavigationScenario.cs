using Training.Lessons.Parameters;
using Training.Lessons.Scenario.Interface;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

namespace Training.Lessons.Scenario.Scenaries.Seeker
{
    public class SeekerNavigationScenario: IScenario
    {
        public ScenarioConfiguration Configuration { get; }

        public void CollectObservations(VectorSensor sensor)
        {
            throw new System.NotImplementedException();
        }

        public void WriteMask(IDiscreteActionMask mask)
        {
            throw new System.NotImplementedException();
        }
    }
}