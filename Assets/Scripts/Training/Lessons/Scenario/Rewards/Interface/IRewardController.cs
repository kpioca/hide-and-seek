namespace Training.Lessons.Rewards.Interface
{
    public interface IRewardController
    {
        void ApplyProfile(RewardProfile profile);
        void Evaluate(RewardContext rewardContext);
        void Handle<TEvent>(TEvent rewardEvent);
        
    }
}