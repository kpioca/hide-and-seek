namespace Training.Lessons.Rewards.Interface
{
    public interface IRewardController
    {
        void ApplyProfile(RewardProfile profile);
        float Evaluate(RewardContext rewardContext);
        void Handle<TEvent>(TEvent rewardEvent);
        
    }
}