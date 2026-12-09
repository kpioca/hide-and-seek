using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards
{
    public readonly struct RewardEventDefinition
    {
        public IRewardEventStrategy Strategy { get; }
        public float Weight { get; }
        
        public RewardEventDefinition(IRewardEventStrategy strategy, float weight)
        {
            Strategy = strategy;
            Weight = weight;
        }
    }
}