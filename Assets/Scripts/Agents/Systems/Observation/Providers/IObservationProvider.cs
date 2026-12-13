using Training.Lessons.Scenario.Observations.Data;
using Unity.MLAgents.Sensors;

namespace Training.Lessons.Scenario.Observations.Providers
{
    /// <summary>
    /// Интерфейс сборщика наблюдений, отвечающий за наблюдения определенного типа
    /// </summary>
    public interface IObservationProvider
    {
        void ApplyProfile(ObservationProfile profile);
        void AddObservationsToSensor(VectorSensor sensor);
    }
}