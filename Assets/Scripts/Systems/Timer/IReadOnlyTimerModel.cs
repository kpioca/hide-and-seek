using System;
using UniRx;

namespace Systems.Timer
{
    public interface IReadOnlyTimerModel
    {
        IReadOnlyReactiveProperty<float> CurrentTimeReactive { get; }
        event Action TimeExpired;
    }
}