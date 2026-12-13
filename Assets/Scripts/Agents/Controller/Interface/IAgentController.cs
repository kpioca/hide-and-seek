using Agents.Actions;
using Training.Lessons.Actions;
using Unity.MLAgents.Sensors;

namespace Agents.Controller.Interface
{
    public interface IAgentController
    {
        void CollectObservations(VectorSensor sensor);
        void ExecuteAction(AgentAction action);
    }
}