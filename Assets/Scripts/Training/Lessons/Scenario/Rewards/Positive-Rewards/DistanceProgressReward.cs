using UnityEngine;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards.Positive_Rewards
{
    public class DistanceProgressReward: IRewardStrategy
    {
        public float Calculate(RewardContext context, float weight)
        {
            if (!context.HasTarget)
                return 0f;

            float oldDistance = Vector2.Distance(
                new Vector2(context.OldPosition.x, context.OldPosition.z),
                new Vector2(context.TargetPosition.x, context.TargetPosition.z));
            float newDistance = Vector2.Distance(
                new Vector2(context.Position.x, context.Position.z),
                new Vector2(context.TargetPosition.x, context.TargetPosition.z));

            // Положительный вес награждает приближение к цели и штрафует удаление от неё.
            return (oldDistance - newDistance) * weight;
        }
    }
}
