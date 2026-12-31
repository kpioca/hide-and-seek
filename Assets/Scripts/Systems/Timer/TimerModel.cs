using System;
using UniRx;
using UnityEngine;

namespace Systems.Timer
{
    public class TimerModel : ITimerModel
    {
        private readonly ReactiveProperty<float> _currentTime = new();
        public IReadOnlyReactiveProperty<float> CurrentTimeReactive => _currentTime;

        public float CurrentTime
        {
            get => _currentTime.Value;
            set => _currentTime.Value = Mathf.Max(0f, value);
        }

        public void SetTime(float time) => CurrentTime = time;

        #region Events

        public event Action TimeExpired;

        #endregion
    }
}
