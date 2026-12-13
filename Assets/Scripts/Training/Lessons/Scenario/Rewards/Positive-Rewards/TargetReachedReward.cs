using System;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards.Positive_Rewards
{
    public class TargetReachedReward: IRewardEventStrategy<TargetReachedReward>
    {
        public Type EventType => typeof(TargetReachedReward);
        public RewardStrategyEventID ID => RewardStrategyEventID.TargetReached;
        public float Calculate(TargetReachedReward rewardEvent, float weight)
        {
            return weight;
        }
    }
}