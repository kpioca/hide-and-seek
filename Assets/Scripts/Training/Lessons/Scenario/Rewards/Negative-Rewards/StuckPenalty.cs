using UnityEngine;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards.Negative_Rewards
{
    public class StuckPenalty: IRewardStrategy
    {
        public float Calculate(RewardContext context, float weight)
        {
            float moved = Vector2.Distance(
                new Vector2(context.OldPosition.x, context.OldPosition.z),
                new Vector2(context.Position.x, context.Position.z));
            return moved < 0.0001f ? weight : 0f;
        }
    }
}
