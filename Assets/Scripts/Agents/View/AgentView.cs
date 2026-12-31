using Agents.Actions;
using Agents.Controller.Interface;
using Agents.Facade;
using Training.Environment.Interface;
using Training.Lessons.Rewards.Events;
using Training.Lessons.Scenario;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;
using Zenject;

namespace Agents
{
    public class AgentView: Agent
    {
        [field: SerializeField] public Transform Model { get; private set; }
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }
        [field: SerializeField] public RayPerceptionSensorComponent3D RaySensor { get; private set; }
        [Inject] public AgentFacade Facade { get; private set; }
        [Inject] protected IAgentController _agentController;
        [Inject] protected ScenarioContext _scenarioContext;
        [Inject] protected IEpisodeManager _episodeManager;
        [Inject] private ScenarioRewardEventCaller _rewardEvents;

        [SerializeField] private float _collisionRewardCooldown = 0.5f;
        private float _lastCollisionRewardTime = -999f;
        private Vector3 _previousPosition;
        private Vector3 _localVelocity;

        /// <summary>
        /// Фактическая скорость в локальной системе координат по перемещению
        /// между физическими шагами. Не зависит от того, двигает ли контроллер
        /// тело через MovePosition, силу или линейную скорость.
        /// </summary>
        public Vector3 LocalVelocity => _localVelocity;

        public override void CollectObservations(VectorSensor sensor)
        {
            _agentController.CollectObservations(sensor);
        }

        public override void OnActionReceived(ActionBuffers actions)
        {
            AgentAction agentAction = new(actions);

            // Плотная награда относится к переходу, завершившемуся перед этим шагом:
            // движение исполняется в FixedUpdate, поэтому фактическая позиция доступна здесь.
            _agentController.PrepareStep();

            // Состояние IAgentState меняется до проверки завершения; терминальная награда
            // успевает начислиться из события раньше, чем ML-Agents сбросит эпизод.
            if (_episodeManager != null &&
                _episodeManager.TryCompleteByAgent(_agentController.State.ID, Facade.Transform.position))
                return;

            _agentController.ExecuteAction(agentAction);
        }

        public override void OnEpisodeBegin()
        {
            _lastCollisionRewardTime = -999f;
            ResetMotionTracking();
        }

        private void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;
            if (deltaTime <= 0f)
                return;

            Vector3 position = transform.position;
            _localVelocity = transform.InverseTransformDirection((position - _previousPosition) / deltaTime);
            _previousPosition = position;
        }

        public void ResetMotionTracking()
        {
            _previousPosition = transform.position;
            _localVelocity = Vector3.zero;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision == null || collision.collider == null || collision.collider.isTrigger)
                return;
            if (_rewardEvents == null || Time.time - _lastCollisionRewardTime < _collisionRewardCooldown)
                return;

            _lastCollisionRewardTime = Time.time;
            _rewardEvents.NotifyCollision(_agentController.State.ID);
        }
    }
}
