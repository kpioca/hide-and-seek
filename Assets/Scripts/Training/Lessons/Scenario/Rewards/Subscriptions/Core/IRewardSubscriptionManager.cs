namespace Training.Lessons.Rewards.Interface
{
    public interface IRewardSubscriptionManager
    {
        void ApplyProfile(RewardProfile profile);
        void UnSubscribeAll();
    }
}