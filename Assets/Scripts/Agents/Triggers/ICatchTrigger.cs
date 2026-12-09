using System;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Rewards.Positive_Rewards.Events;

namespace Agents.Triggers
{
    public interface ICatchTrigger: IRewardEventCaller<TargetReachedEvent>
    {
        event Action<TargetReachedEvent> TargetReached;
        
        event Action<TargetReachedEvent> IRewardEventCaller<TargetReachedEvent>.RewardCalled
        {
            add => TargetReached += value;
            remove => TargetReached -= value;
        }
    }
}