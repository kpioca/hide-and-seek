using System;
using System.Collections.Generic;
using MathNet.Numerics;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards
{
    public sealed class RewardController: IRewardController
    {
        private readonly RewardProfile _profile;
        private readonly AgentModel _agent;

        public void Evaluate(RewardContext rewardContext)
        {
            foreach (var definition in _profile.Strategies)
                definition.Strategy.Calculate(rewardContext, definition.Weight);
        }

        public void Handle<TEvent>(TEvent rewardEvent)
        {
            if(!_profile.EventStrategies.TryGetValue(typeof(TEvent), 
                   out var strategies))
                throw new ArgumentException($"Нет стратегий с событием типа: {typeof(TEvent).Name}");

            foreach (var definition in strategies)
            {
                var typedStrategy = definition.Strategy as IRewardEventStrategy<TEvent>;
                AddReward(typedStrategy.Calculate(rewardEvent, definition.Weight));
            }
        }

        private void AddReward(float reward)
        {
            if(!reward.AlmostEqual(0, 1e-2))
                _agent.AddReward(reward);
        }
    }
}