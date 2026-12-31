using System;

namespace Systems.Timer
{
    public interface ITimerController
    {
        event Action TimeExpired;
        float Duration { get; }
        float RemainingTime { get; }
        void StartTimer(float duration);
        void StopTimer();
    }
}
