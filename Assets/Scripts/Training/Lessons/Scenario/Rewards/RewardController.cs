using System;
using System.Collections.Generic;
using System.Linq;
using Agents.Facade;
using Logging;
using Logging.Interfaces;
using MathNet.Numerics;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards
{
    public sealed class RewardController: IRewardController
    {
        private readonly IRewardStrategyRegistry _registry;
        private readonly AgentFacade _agent;
        private readonly ILogger _logger;
        
        private RewardProfile _profile;
        private Dictionary<RewardStrategyEventID, RewardEventDefinition> _eventDefinitionsDict;

        public RewardController(IRewardStrategyRegistry registry, ILogger logger, AgentFacade agent)
        {
            _registry = registry;
            _logger = logger;
            _agent = agent;
        }

        public void ApplyProfile(RewardProfile profile)
        {
            _profile = profile;
            _eventDefinitionsDict = profile.EventStrategies.ToDictionary(definition => definition.Strategy);
        }
        
        
        public float Evaluate(RewardContext rewardContext)
        {
            if (_profile.Strategies == null)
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
            var strategies = _registry.GetStrategies<TEvent>()
                .OrderBy(strategy => strategy.CalculationType)
                .ToList();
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
            if(!reward.AlmostEqual(0, 1e-2))
                _agent.AddReward(reward);
        }

        private void SetReward(float reward)
        {
            _agent.SetReward(reward);
        }
    }
}