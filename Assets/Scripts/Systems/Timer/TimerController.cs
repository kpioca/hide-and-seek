using System.Threading;
using Cysharp.Threading.Tasks;

namespace Systems.Timer
{
    public class TimerController: ITimerController
    {
        private ITimerModel _timerModel;
        private CancellationTokenSource _cts;
        
        public void StartTimer(float duration)
        {
            StopTimer();
            _cts = new CancellationTokenSource();
            Timer(duration, _cts.Token).Forget();
        }

        public void StopTimer()
        {
            _cts?.Cancel();
            _timerModel.SetTime(0);
        }

        private async UniTaskVoid Timer(float duration, CancellationToken token)
        {
            _timerModel.SetTime(duration);
            while (!token.IsCancellationRequested && _timerModel.CurrentTime > 0)
            {
                await UniTask.Delay(1000, cancellationToken: token);
                _timerModel.CurrentTime--;
            }
        }
    }
}