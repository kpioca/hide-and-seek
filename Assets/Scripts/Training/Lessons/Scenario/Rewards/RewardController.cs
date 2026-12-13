using System;
using System.Collections.Generic;
using System.Linq;
using Agents.Facade;
using MathNet.Numerics;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards
{
    public sealed class RewardController: IRewardController
    {
        private readonly IRewardStrategyRegistry _registry;
        private readonly AgentFacade _agent;
        
        private RewardProfile _profile;
        private Dictionary<RewardStrategyEventID, RewardEventDefinition> _eventDefinitionsDict;

        public RewardController(IRewardStrategyRegistry registry, AgentFacade agent)
        {
            _registry = registry;
            _agent = agent;
        }

        public void ApplyProfile(RewardProfile profile)
        {
            _profile = profile;
            _eventDefinitionsDict = profile.EventStrategies.ToDictionary(definition => definition.Strategy);
        }
        
        
        public void Evaluate(RewardContext rewardContext)
        {
            foreach (var definition in _profile.Strategies)
                _registry.GetStrategy(definition.Strategy)
                    .Calculate(rewardContext, definition.Weight);
        }

        public void Handle<TEvent>(TEvent rewardEvent)
        {
            var strategies = _registry.GetStrategies<TEvent>();
            foreach (var strategy in strategies)
            {
                if(_eventDefinitionsDict.TryGetValue(strategy.ID, out var definition))
                    AddReward(strategy.Calculate(rewardEvent, definition.Weight));
            }
        }

        private void AddReward(float reward)
        {
            if(!reward.AlmostEqual(0, 1e-2))
                _agent.AddReward(reward);
        }
    }
}