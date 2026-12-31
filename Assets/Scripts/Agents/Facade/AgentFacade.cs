using System;
using Agents.Controller.Interface;
using Logging;
using Training.Lessons.Actions;
using Training.Lessons.Rewards;
using Training.Lessons.Scenario.Interface;
using Training.Lessons.Scenario.Observations.Data;
using Training.Lessons.Scenario.Observations.Interface;
using Unity.MLAgents;
using UnityEngine;
using Zenject;
using ILogger = Logging.Interfaces.ILogger;

namespace Agents.Facade
{
    public class AgentFacade
    {
        public Transform Transform { get; }
        
        public Agent Agent { get; }

        /// <summary>
        /// Сценарий хранит состояние в модели агента; фасад только предоставляет к нему доступ.
        /// </summary>
        public IAgentState State => _agentController.State;
        public Guid ID => State.ID;
        
        private readonly IObservationCollector _observationCollector;
        private readonly IAgentController _agentController;

        [Inject] private readonly ILogger _logger;
        
        public AgentFacade(Agent agent, IAgentController agentController, IObservationCollector observationCollector)
        {
            Agent = agent;
            _agentController = agentController;
            _observationCollector = observationCollector;
            Transform = agent.transform;
        }

        public void ApplyObservationProfile(ObservationProfile profile)
        {
            if (_observationCollector == null)
            {
                _logger.LogError(this, "Observation Collector is null", LogTag.AGENT_INFO);
                return;
            }
            _observationCollector.ApplyProfile(profile);
        }

        public void ApplyRewardProfile(RewardProfile profile)
        {
            if (_agentController == null)
            {
                _logger.LogError(this, "Agent Controller is null", LogTag.AGENT_INFO);
                return;
            }
            _agentController.ApplyRewardProfile(profile);
        }

        public void ResetForEpisode()
        {
            _agentController.ResetForEpisode();
        }

        public void SetReward(float reward)
        {
            Agent.SetReward(reward);
        }
        public void AddReward(float increment)
        {
            Agent.AddReward(increment);
        }
    }
}
