namespace Training.Lessons.Rewards.Interface
{
    public interface IRewardController
    {
        void Evaluate(RewardContext rewardContext);
        void Handle<TEvent>(TEvent rewardEvent);
        
    }
}