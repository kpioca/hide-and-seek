using Agents.Actions;
using Agents.Actions.Interface;
using Agents.Agents;
using Agents.Controller.Interface;
using Agents.Model.Interface;
using Training.Lessons.Actions;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Scenario.Observations;
using Training.Lessons.Scenario.Observations.Interface;
using Unity.MLAgents.Sensors;
using Zenject;

namespace Agents.Controller
{
    public abstract class AgentController: IAgentController
    {
        protected readonly IAgentModel _model;
        protected readonly IAgentView _view;
        
        [Inject] private readonly IObservationCollector _observationCollector;
        [Inject] private readonly IRewardController _rewardController;
        [Inject] private readonly IRewardSubscriptionManager _rewardSubscriptionManager;
        [Inject] private readonly IActionHandler _actionHandler;

        public AgentController(IAgentModel model, IAgentView view)
        {
            _model = model;
            _view = view;
        }
        
        public void CollectObservations(VectorSensor sensor)
        {
            _observationCollector.AddObservations(sensor);
        }

        public void ExecuteAction(AgentAction action)
        {
            _actionHandler.Execute(action);
        }
    }
}