using Agents.Actions;
using Agents.Actions.Interface;
using Agents.Agents;
using Agents.Controller.Interface;
using Agents.Model.Interface;
using Training.Lessons.Actions;
using Training.Lessons.Rewards;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Scenario;
using Training.Lessons.Scenario.Observations;
using Training.Lessons.Scenario.Observations.Interface;
using Training.Lessons.Scenario.Interface;
using Unity.MLAgents.Sensors;
using UnityEngine;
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
        [Inject] private readonly RewardContext _rewardContext;
        [Inject] private readonly ScenarioContext _scenarioContext;

        public AgentController(IAgentModel model, IAgentView view)
        {
            _model = model;
            _view = view;
        }

        public IAgentState State => _model;

        public void ApplyRewardProfile(RewardProfile profile)
        {
            _rewardController.ApplyProfile(profile);
            _rewardSubscriptionManager.ApplyProfile(profile);
        }
        
        public void CollectObservations(VectorSensor sensor)
        {
            _observationCollector.AddObservations(sensor);
        }

        public void ExecuteAction(AgentAction action)
        {
            _actionHandler.Execute(action);
        }

        public void PrepareStep()
        {
            Vector3 currentPosition = _view.Facade.Transform.position;

            // На входе следующего шага Position — это фактическая позиция после
            // предыдущего действия, а OldPosition — позиция на прошлом шаге.
            _rewardContext.OldPosition = _rewardContext.Position;
            _rewardContext.Position = currentPosition;
            _rewardContext.HasTarget = _scenarioContext != null && _scenarioContext.HasActiveTarget;
            if (_rewardContext.HasTarget)
                _rewardContext.TargetPosition = _scenarioContext.ActiveTargetPosition;
            _rewardContext.ReachedTarget = _model.IsTargetReached;
            _rewardContext.Collided = false;

            float denseReward = _rewardController.Evaluate(_rewardContext);
            if (!Mathf.Approximately(denseReward, 0f))
                _view.Facade.AddReward(denseReward);
        }

        public void ResetForEpisode()
        {
            _model.Reset();
            _actionHandler.Stop();
            if (_view is AgentView agentView)
                agentView.ResetMotionTracking();
            _rewardContext.Reset(_view.Facade.Transform.position);
        }
    }
}
