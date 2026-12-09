using Unity.MLAgents.Sensors;

namespace Training.Lessons.Scenario.Observations.Providers
{
    public interface IObservationProvider
    {
        void AddObservationsToSensor(VectorSensor sensor);
    }
}