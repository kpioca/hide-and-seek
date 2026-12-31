using UnityEngine;

namespace Agents.Systems.Interface
{
    public interface IMovementController
    {
        void Move(Vector2 movement, float speed);
        void Rotate(float rotationY);
        void Stop();
    }
}
