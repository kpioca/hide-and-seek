using Unity.MLAgents.Sensors;

namespace Agents.Controller.Interface
{
    public interface IAgentController
    {
        void CollectObservations(VectorSensor sensor);
    }
}