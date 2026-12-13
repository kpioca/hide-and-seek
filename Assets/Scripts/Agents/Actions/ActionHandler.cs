using Agents.Actions.Interface;
using Agents.Systems.Interface;
using MathNet.Numerics;
using Zenject;

namespace Agents.Actions
{
    public class ActionHandler: IActionHandler
    {
        [Inject] private IMovementController _movementController;
        [Inject] private IAgentGrabSystem _grabSystem;
        
        public void Execute(AgentAction action)
        {
             if(action.SpeedMovement > 0.01 && !action.Movement.sqrMagnitude.AlmostEqual(0))
                 _movementController.Move(action.Movement, action.SpeedMovement);
             _movementController.Rotate(action.RotationY);

            if (action.GrabActive)
                _grabSystem.TryGrab();
        }
    }
}