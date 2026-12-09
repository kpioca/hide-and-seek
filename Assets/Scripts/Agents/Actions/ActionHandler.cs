using Agents.Actions.Interface;
using Agents.Systems.Interface;
using Zenject;

namespace Agents.Actions
{
    public class ActionHandler: IActionHandler
    {
        [Inject] private IMovementController _movementController;
        [Inject] private IAgentGrabSystem _grabSystem;
        
        public void Execute(AgentAction action)
        {
            if(action.SpeedMovement > 0.01)
                _movementController.Move(action.Movement, action.SpeedMovement);
            _movementController.Rotate(action.RotationY);

            if (action.GrabActive)
                _grabSystem.TryGrab();
        }
    }
}