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
    [SerializeField] private float _rotationSpeedDegrees = 180f;
    public Transform Model => _view.transform;
    public Rigidbody Rigidbody => _view.Rigidbody;

    private CancellationTokenSource _cts;

    public void Move(Vector2 movement, float speed)
    {
        CancelMove();
        speed = Mathf.Clamp01(speed);
        if (speed <= 0f)
            return;
        _cts = new CancellationTokenSource();
        MoveLoopAsync(movement, speed, _cts.Token).Forget();
    }

    public void Rotate(float rotationY)
    {
        if (Mathf.Approximately(rotationY, 0f))
            return;

        Model.Rotate(
            Vector3.up,
            Mathf.Clamp(rotationY, -1f, 1f) * _rotationSpeedDegrees * Time.fixedDeltaTime,
            Space.World);
    }

    public void Stop()
    {
        CancelMove();
        if (Rigidbody != null)
        {
            Rigidbody.linearVelocity = Vector3.zero;
            Rigidbody.angularVelocity = Vector3.zero;
        }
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
        if (_cts == null)
            return;
        _cts.Cancel();
        _cts.Dispose();
        _cts = null;
    }

    #region Subscribe Methods
    #endregion

    #region Event Handlers
    #endregion
}
