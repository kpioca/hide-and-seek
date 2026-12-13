using System;
using Training.Lessons.Rewards.Enum;

namespace Training.Lessons.Rewards.Interface
{
    public interface IRewardEventStrategy<TEvent>: IRewardEventStrategy
    {
        float Calculate(TEvent rewardEvent, float weight);
    }

    public interface IRewardEventStrategy
    {
        Type EventType { get; }
        RewardStrategyEventID ID { get; }
        RewardCalculationType CalculationType { get; }
    }
}