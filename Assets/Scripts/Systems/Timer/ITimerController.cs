namespace Systems.Timer
{
    public interface ITimerController
    {
        void StartTimer(float duration);
        void StopTimer();
    }
}