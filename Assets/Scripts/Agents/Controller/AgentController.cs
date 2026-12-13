using Agents.Agents;
using Agents.Controller.Interface;
using Agents.Model.Interface;
using Training.Lessons.Scenario.Observations;
using Training.Lessons.Scenario.Observations.Interface;
using Unity.MLAgents.Sensors;

namespace Agents.Controller
{
    public class AgentController: IAgentController
    {
        private readonly IAgentModel _model;
        private readonly IAgentView _view;
        private readonly IObservationCollector _observationCollector;

        public AgentController(IAgentModel model, IAgentView view, IObservationCollector observationCollector)
        {
            _model = model;
            _view = view;
            _observationCollector = observationCollector;
        }

        public void CollectObservations(VectorSensor sensor)
        {
            _observationCollector.AddObservations(sensor);
        }
    }
}