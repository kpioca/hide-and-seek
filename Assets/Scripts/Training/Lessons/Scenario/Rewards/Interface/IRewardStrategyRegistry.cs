using System;
using System.Collections.Generic;
using Training.Lessons.Rewards.Enum;

namespace Training.Lessons.Rewards.Interface
{
    public interface IRewardStrategyRegistry
    {
        IRewardStrategy GetStrategy(RewardStrategyID strategy);
        IRewardEventStrategy GetStrategy(RewardStrategyEventID strategy);
        IEnumerable<IRewardEventStrategy<TEvent>> GetStrategies<TEvent>();
    }
}