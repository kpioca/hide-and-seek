using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Systems.Timer
{
    public class TimerController: ITimerController
    {
        private readonly ITimerModel _timerModel;
        private CancellationTokenSource _cts;

        public float Duration { get; private set; }
        public float RemainingTime => _timerModel.CurrentTime;
        public event Action TimeExpired;

        [Inject]
        public TimerController(ITimerModel timerModel)
        {
            _timerModel = timerModel;
        }
        
        public void StartTimer(float duration)
        {
            StopTimer();
            Duration = Math.Max(0f, duration);
            _cts = new CancellationTokenSource();
            _timerModel.SetTime(Duration);
            RunTimer(Duration, _cts.Token).Forget();
        }

        public void StopTimer()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
            _timerModel.SetTime(0);
        }

        private async UniTaskVoid RunTimer(float duration, CancellationToken token)
        {
            try
            {
                float remaining = duration;
                while (!token.IsCancellationRequested && remaining > 0f)
                {
                    await UniTask.Delay(1000, cancellationToken: token);
                    if (token.IsCancellationRequested)
                        return;

                    remaining = Math.Max(0f, remaining - 1f);
                    _timerModel.SetTime(remaining);
                }

                if (!token.IsCancellationRequested)
                    TimeExpired?.Invoke();
            }
            catch (OperationCanceledException)
            {
                // Штатная отмена при завершении эпизода.
            }
        }
    }
}
