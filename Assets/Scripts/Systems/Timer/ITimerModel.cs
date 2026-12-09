namespace Systems.Timer
{
    public interface ITimerModel: IReadOnlyTimerModel
    {
        float CurrentTime { get; set; }
        void SetTime(float time);
    }
}