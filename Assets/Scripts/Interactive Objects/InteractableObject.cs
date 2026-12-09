
using Agents.Agents;
using UnityEngine;

public class InteractableObject: MonoBehaviour
{
    public enum State
    {
        Free,
        Locked,
        Secured,
        Hacked
    }

    [SerializeField] private Rigidbody _rigidbody;
    private State _state;
    private float _idleTimeout = 10f;
    private float _secureTime = 2f;
    private float _hackTime = 3f;
    private bool _isMoving = false;
    private bool _isProcessing = false;
    private AgentModel _currentProcessor;
    private FixedJoint _activeJoint;

    private Coroutine _idleTimerCoroutine;
    private Coroutine _processCoroutine;

    public bool CanMove(IAgentView agent)
    {
        if (_isProcessing) return false;
        switch (_state)
        {
            case State.Free: return true;
            case State.Locked: return false;
            case State.Secured: return agent is IHiderView;
            case State.Hacked: return agent is ISeekerView;
            default: return false;
        }
    }

    public bool StartMove(IAgentView agent)
    {
        if (CanMove(agent))
        {
            _isMoving = true;
            _activeJoint = agent.Facade.Transform.gameObject.AddComponent<FixedJoint>();
            _activeJoint.connectedBody = _rigidbody;
            _activeJoint.breakForce = Mathf.Infinity;
            _activeJoint.enableCollision = false;

            _rigidbody.useGravity = false;
            _rigidbody.linearDamping = 5f;
            _rigidbody.angularDamping = 5f;
            return true;
        }

        return false;
    }

    public bool StopMove()
    {
        if (_isMoving)
        {
            _isMoving = false;
            _rigidbody.useGravity = true;
            _rigidbody.linearDamping = 0f;
            _rigidbody.angularDamping = 0.05f;
            return true;
        }

        return false;
    }


}
