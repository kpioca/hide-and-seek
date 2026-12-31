using System;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Rewards.Negative_Rewards;
using Training.Lessons.Rewards.Positive_Rewards.Events;

namespace Training.Lessons.Rewards.Events
{
    /// <summary>
    /// Общая шина событий награды. Событие содержит ID агента, поэтому
    /// один сценарий может обслуживать несколько агентов без перекрёстных выплат.
    /// </summary>
    public sealed class ScenarioRewardEventCaller :
        IRewardEventCaller<TargetReachedEvent>,
        IRewardEventCaller<CollisionEvent>
    {
        public event Action<TargetReachedEvent> TargetReached;
        public event Action<CollisionEvent> Collided;

        event Action<TargetReachedEvent> IRewardEventCaller<TargetReachedEvent>.RewardCalled
        {
            add => TargetReached += value;
            remove => TargetReached -= value;
        }

        event Action<CollisionEvent> IRewardEventCaller<CollisionEvent>.RewardCalled
        {
            add => Collided += value;
            remove => Collided -= value;
        }

        public void NotifyTargetReached(Guid agentId, float elapsedTime)
        {
            TargetReached?.Invoke(new TargetReachedEvent(agentId, elapsedTime));
        }

        public void NotifyCollision(Guid agentId)
        {
            Collided?.Invoke(new CollisionEvent(agentId));
        }
    }
}
