using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards
{
    public readonly struct RewardDefinition
    {
        public IRewardStrategy Strategy { get; }
        public float Weight { get; }
        
        public RewardDefinition(IRewardStrategy strategy, float weight)
        {
            Strategy = strategy;
            Weight = weight;
        }
    }
}