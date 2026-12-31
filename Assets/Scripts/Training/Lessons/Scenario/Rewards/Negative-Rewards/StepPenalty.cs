using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards.Negative_Rewards
{
    public class StepPenalty: IRewardStrategy
    {
        public float Calculate(RewardContext context, float weight)
        {
            // Знак задаётся весом в RewardProfile (для штрафа вес отрицательный).
            return weight;
        }
    }
}
