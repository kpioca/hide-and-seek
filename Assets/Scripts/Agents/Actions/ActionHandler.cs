using Agents.Actions.Interface;
using Agents.Systems.Interface;
using MathNet.Numerics;
using Zenject;

namespace Agents.Actions
{
    /// <summary>
    /// Исполнитель действий агентов, направляющий команды в системы агента
    /// </summary>
    public class ActionHandler: IActionHandler
    {
        [Inject] private IMovementController _movementController;
        [Inject] private IAgentGrabSystem _grabSystem;
        
        public void Execute(AgentAction action)
        {
            if (action.SpeedMovement > 0.01f && action.Movement.sqrMagnitude > 1e-6f)
                _movementController.Move(action.Movement, action.SpeedMovement);
            else
                _movementController.Stop();

            _movementController.Rotate(action.RotationY);

            if (action.GrabActive)
                _grabSystem.TryGrab();
        }

        public void Stop()
        {
            _movementController.Stop();
        }
    }
}
