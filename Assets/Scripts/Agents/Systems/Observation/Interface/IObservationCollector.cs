using Training.Lessons.Scenario.Observations.Data;
using Unity.MLAgents.Sensors;

namespace Training.Lessons.Scenario.Observations.Interface
{
    /// <summary>
    /// Интерфейс главного сборщика наблюдений
    /// </summary>
    public interface IObservationCollector
    {
        void ApplyProfile(ObservationProfile profile);
        public void AddObservations(VectorSensor sensor);
    }
}