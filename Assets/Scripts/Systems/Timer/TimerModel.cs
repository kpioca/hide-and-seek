using System;
using UniRx;

namespace Systems.Timer
{
    public class TimerModel
    {
        private readonly ReactiveProperty<float> _currentTime = new();
        public IReadOnlyReactiveProperty<float> CurrentTimeReactive => _currentTime;

        public float CurrentTime
        {
            get => _currentTime.Value;
            private set
            {
                if (value <= 0)
                {
                    _currentTime.Value = 0;
                    TimeExpired?.Invoke();
                    return;
                }
                _currentTime.Value = value;
            }
        }

        #region Events

        public event Action TimeExpired;

        #endregion
    }
}