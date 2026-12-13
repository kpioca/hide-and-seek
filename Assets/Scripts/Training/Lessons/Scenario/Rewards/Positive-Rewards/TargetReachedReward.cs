using System;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Rewards.Positive_Rewards.Events;

namespace Training.Lessons.Rewards.Positive_Rewards
{
    public class TargetReachedReward: IRewardEventStrategy<TargetReachedEvent>
    {
        public Type EventType => typeof(TargetReachedEvent);
        public RewardStrategyEventID ID => RewardStrategyEventID.TargetReached;
        public RewardCalculationType CalculationType => RewardCalculationType.Terminal;
        public float Calculate(TargetReachedEvent rewardEvent, float weight)
        {
            return weight;
        }
    }
}