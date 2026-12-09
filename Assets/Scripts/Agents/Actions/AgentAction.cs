using Unity.MLAgents.Actuators;
using UnityEngine;

namespace Agents.Actions
{
    public readonly struct AgentAction
    {
        public readonly Vector2 Movement;
        public readonly float RotationY;
        public readonly float SpeedMovement;
        public readonly bool GrabActive;
        public readonly bool AbilityActive;
        
        public AgentAction(ActionBuffers buffers)
        {
            float moveX = buffers.ContinuousActions[0];
            float moveZ = buffers.ContinuousActions[1];
            float rotationY = buffers.ContinuousActions[2];
            float speedMovement = buffers.ContinuousActions[3];
            var interaction = buffers.DiscreteActions[0];
            
            Movement = new Vector3(moveX, moveZ).normalized;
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