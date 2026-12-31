using Unity.MLAgents.Actuators;
using UnityEngine;

namespace Agents.Actions
{
    /// <summary>
    /// Конкретное действие агента
    /// </summary>
    public readonly struct AgentAction
    {
        public readonly Vector2 Movement;
        public readonly float RotationY;
        public readonly float SpeedMovement;
        public readonly bool GrabActive;
        public readonly bool AbilityActive;
        
        public AgentAction(ActionBuffers buffers)
        {
            float moveX = Mathf.Clamp(buffers.ContinuousActions[0], -1f, 1f);
            float moveZ = Mathf.Clamp(buffers.ContinuousActions[1], -1f, 1f);
            float rotationY = Mathf.Clamp(buffers.ContinuousActions[2], -1f, 1f);
            float speedMovement = Mathf.Clamp01(buffers.ContinuousActions[3]);
            var interaction = buffers.DiscreteActions[0];

            Vector2 movement = new Vector2(moveX, moveZ);
            Movement = movement.sqrMagnitude > 1e-8f ? movement.normalized : Vector2.zero;
            RotationY = rotationY;
            SpeedMovement = speedMovement;
            GrabActive = false;
            AbilityActive = false;
            
            switch (interaction)
            {
                case 1:
                    GrabActive = true;
                    break;
                case 2:
                    AbilityActive = true;
                    break;
            }
        }
    }
}
