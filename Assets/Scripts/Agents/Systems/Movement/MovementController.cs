using System;
using System.Threading;
using Agents;
using Agents.Scriptable_Objects;
using Agents.Systems.Interface;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class MovementController : IMovementController
{
    [Inject] private readonly AgentView _view;
    [Inject] private readonly AgentConfig _agentConfig;
    public Transform Model => _view.transform;
    public Rigidbody Rigidbody => _view.Rigidbody;

    private CancellationTokenSource _moveCts;
    private CancellationTokenSource _rotationCts;

    public void Move(Vector2 movement, float speed)
    {
        CancelMove();
        float maxSpeed = _agentConfig != null ? _agentConfig.MaxSpeedMovement : 0f;
        float movementSpeed = Mathf.Clamp01(speed) * maxSpeed;
        if (movement.sqrMagnitude <= 1e-8f || movementSpeed <= 0f || Rigidbody == null)
            return;

        _moveCts = new CancellationTokenSource();
        Vector3 direction = new Vector3(movement.x, 0f, movement.y).normalized;
        MoveLoopAsync(direction, movementSpeed, _moveCts.Token).Forget();
    }

    public void Rotate(float rotationY)
    {
        CancelRotation();
        rotationY = Mathf.Clamp(rotationY, -1f, 1f);
        float rotationSpeed = _agentConfig != null ? _agentConfig.RotationSpeedDegrees : 0f;
        if (Mathf.Approximately(rotationY, 0f) || rotationSpeed <= 0f)
            return;

        _rotationCts = new CancellationTokenSource();
        RotateLoopAsync(rotationY, rotationSpeed, _rotationCts.Token).Forget();
    }

    public void Stop()
    {
        CancelMove();
        CancelRotation();
        if (Rigidbody != null)
        {
            Rigidbody.linearVelocity = Vector3.zero;
            Rigidbody.angularVelocity = Vector3.zero;
        }
    }

    private async UniTaskVoid MoveLoopAsync(
        Vector3 direction,
        float speed,
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
            if (cancellationToken.IsCancellationRequested || Rigidbody == null)
                break;

            Rigidbody.MovePosition(
                Rigidbody.position + direction * (speed * Time.fixedDeltaTime));
        }
    }

    private async UniTaskVoid RotateLoopAsync(
        float rotationY,
        float rotationSpeed,
        CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
            if (cancellationToken.IsCancellationRequested)
                break;

            Model.Rotate(
                Vector3.up,
                rotationY * rotationSpeed * Time.fixedDeltaTime,
                Space.World);
        }
    }

    private void CancelMove()
    {
        if (_moveCts == null)
            return;
        _moveCts.Cancel();
        _moveCts.Dispose();
        _moveCts = null;
    }

    private void CancelRotation()
    {
        if (_rotationCts == null)
            return;
        _rotationCts.Cancel();
        _rotationCts.Dispose();
        _rotationCts = null;
    }

    #region Subscribe Methods
    #endregion

    #region Event Handlers
    #endregion
}
