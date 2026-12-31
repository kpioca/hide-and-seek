namespace Training.Lessons.Rewards.Interface
{
    /// <summary>
    /// Приёмник наград ML-Agents. Выделен отдельно, чтобы контроллер награды
    /// не зависел от MonoBehaviour агента и не создавал циклическую зависимость DI.
    /// </summary>
    public interface IRewardReceiver
    {
        void AddReward(float increment);
        void SetReward(float reward);
    }
}
