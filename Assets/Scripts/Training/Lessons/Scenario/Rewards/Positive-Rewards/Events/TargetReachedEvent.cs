namespace Training.Lessons.Rewards.Positive_Rewards.Events
{
    public readonly struct TargetReachedEvent
    {
        public float ElapsedTime { get; }
        public TargetReachedEvent(float elapsedTime)
        {
            ElapsedTime = elapsedTime;
        }
    }
}