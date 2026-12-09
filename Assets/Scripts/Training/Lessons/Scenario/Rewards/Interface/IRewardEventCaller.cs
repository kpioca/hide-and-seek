using System;

namespace Training.Lessons.Rewards.Interface
{
    public interface IRewardEventCaller<TEvent>
    {
        event Action<TEvent> RewardCalled;
    }
}