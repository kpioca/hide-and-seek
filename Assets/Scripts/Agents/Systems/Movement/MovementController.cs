using System;
using Agents;
using Agents.Systems.Interface;
using UnityEngine;
using Zenject;

public class MovementController : IMovementController
{
    [Inject] private AgentView _view;
    public Transform Model => _view.transform;
    public Rigidbody Rigidbody => _view.Rigidbody;

    public void Move(Vector2 movement, float speed)
    {
        Vector3 movement3D = new Vector3(movement.x, 0, movement.y);
        movement3D *= speed * Time.fixedDeltaTime;
        Rigidbody.MovePosition(Rigidbody.position + movement3D);
    }

    public void Rotate(float rotationY)
    {
        Model.rotation = Quaternion.Euler(new Vector3(0, rotationY, 0));
    }

    #region Subscribe Methods
    #endregion

    #region Event Handlers
    #endregion
}
