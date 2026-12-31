using System;
using System.Collections.Generic;
using System.Linq;
using Logging;
using Logging.Interfaces;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Scenario.Interface;

namespace Training.Lessons.Rewards
{
    /// <summary>
    /// Обработка событийных стратегий наград, вычисление наград за текущий шаг
    /// </summary>
    public sealed class RewardController: IRewardController
    {
        private readonly IRewardStrategyRegistry _registry;
        private readonly IRewardReceiver _rewardReceiver;
        private readonly IAgentState _agentState;
        private readonly ILogger _logger;
        
        private RewardProfile _profile;
        private Dictionary<RewardStrategyEventID, RewardEventDefinition> _eventDefinitionsDict = new();

        public RewardController(
            IRewardStrategyRegistry registry,
            ILogger logger,
            IRewardReceiver rewardReceiver,
            IAgentState agentState)
        {
            _registry = registry;
            _logger = logger;
            _rewardReceiver = rewardReceiver;
            _agentState = agentState;
        }

        public void ApplyProfile(RewardProfile profile)
        {
            _profile = profile;
            _eventDefinitionsDict = profile?.EventStrategies?
                .GroupBy(definition => definition.Strategy)
                .ToDictionary(group => group.Key, group => group.First())
                ?? new Dictionary<RewardStrategyEventID, RewardEventDefinition>();
        }
        
        
        public float Evaluate(RewardContext rewardContext)
        {
            if (_profile == null || _profile.Strategies == null)
            {
                _logger.LogWarning(this, "Стратегий для наград не обнаружено!", LogTag.AGENT_INFO);
                return 0;
            }

            float reward = 0;
            foreach (var definition in _profile.Strategies)
            {
                var strategy = _registry.GetStrategy(definition.StrategyID);
                if (strategy == null)
                {
                    _logger.LogWarning(this, $"Стратегии с ID [{definition.StrategyID}] не найдено!",  LogTag.AGENT_INFO);
                    continue;
                }
                reward += strategy.Calculate(rewardContext, definition.Weight);
            }
            return reward;
        }

        public void Handle<TEvent>(TEvent rewardEvent)
        {
            if (rewardEvent is IAgentRewardEvent agentEvent &&
                agentEvent.AgentId != Guid.Empty &&
                agentEvent.AgentId != _agentState.ID)
                return;

            var registeredStrategies = _registry.GetStrategies<TEvent>();
            if (registeredStrategies == null)
                return;

            var strategies = registeredStrategies
                .OrderBy(strategy => strategy.CalculationType)
                .ToList();
            if (strategies.Count == 0)
                return;

            foreach (var strategy in strategies)
            {
                if (_eventDefinitionsDict.TryGetValue(strategy.ID, out var definition))
                {
                    if (strategy.CalculationType == RewardCalculationType.Incremental)
                        AddReward(strategy.Calculate(rewardEvent, definition.Weight));
                    else SetReward(strategy.Calculate(rewardEvent, definition.Weight));
                }
                
            }
        }

        private void AddReward(float reward)
        {
            if (Math.Abs(reward) > float.Epsilon)
                _rewardReceiver.AddReward(reward);
        }

        private void SetReward(float reward)
        {
            _rewardReceiver.SetReward(reward);
        }
    }
}
