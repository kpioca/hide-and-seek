using System;
using System.Threading;
using Agents;
using Agents.Systems.Interface;
using Cysharp.Threading.Tasks;
using MathNet.Numerics;
using UnityEngine;
using Zenject;

public class MovementController : IMovementController
{
    [Inject] private readonly AgentView _view;
    public Transform Model => _view.transform;
    public Rigidbody Rigidbody => _view.Rigidbody;

    private CancellationTokenSource _cts;

    public void Move(Vector2 movement, float speed)
    {
        CancelMove();
        _cts = new CancellationTokenSource();
        MoveLoopAsync(movement, speed, _cts.Token).Forget();
    }

    public void Rotate(float rotationY)
    {
        Model.rotation = Quaternion.Euler(new Vector3(0, rotationY, 0));
    }

    private async UniTaskVoid MoveLoopAsync(Vector2 movement, float speed, CancellationToken cancellationToken)
    {
        if(movement.sqrMagnitude.AlmostEqual(0)) return;
        
        Vector3 direction = new Vector3(movement.x, 0, movement.y).normalized;
        float remainingDistance = movement.magnitude;
        
        while (!cancellationToken.IsCancellationRequested && remainingDistance > 0)
        {
            await UniTask.Yield(PlayerLoopTiming.FixedUpdate, cancellationToken);
            float step = speed * Time.fixedDeltaTime;

            if (step >= remainingDistance)
            {
                Rigidbody.MovePosition(Rigidbody.position + direction * remainingDistance);
                remainingDistance = -1;
            }
            else
            {
                Rigidbody.MovePosition(Rigidbody.position + direction * step);
                remainingDistance -= step;
            }
        }
    }

    private void CancelMove()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }

    #region Subscribe Methods
    #endregion

    #region Event Handlers
    #endregion
}
