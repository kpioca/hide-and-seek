using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards.Negative_Rewards
{
    public class StuckPenalty: IRewardStrategy
    {
        public float Calculate(RewardContext context, float weight)
        {
            throw new System.NotImplementedException();
        }
    }
}