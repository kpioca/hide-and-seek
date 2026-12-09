using Agents;
using Unity.MLAgents.Sensors;

namespace Training.Lessons.Scenario.Observations.Providers
{
    public sealed class SelfObservationProvider: IObservationProvider
    {
        private AgentView _agent;
        
        
        public void AddObservationsToSensor(VectorSensor sensor)
        {
            sensor.AddObservation(_agent.);
        }
    }
}