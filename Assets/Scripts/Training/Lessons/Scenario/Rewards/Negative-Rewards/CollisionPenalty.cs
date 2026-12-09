using System;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards.Negative_Rewards
{
    public class CollisionPenalty: IRewardEventStrategy<CollisionEvent>
    {
        public Type EventType => typeof(CollisionEvent);
        public float Calculate(CollisionEvent rewardEvent, float weight)
        {
            throw new NotImplementedException();
        }
    }
}