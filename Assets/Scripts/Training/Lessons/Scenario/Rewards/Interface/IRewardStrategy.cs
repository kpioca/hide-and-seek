namespace Training.Lessons.Rewards.Interface
{
    public interface IRewardStrategy
    {
        float Calculate(RewardContext context, float weight);
    }
}