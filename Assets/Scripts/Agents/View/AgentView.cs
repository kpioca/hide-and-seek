using Agents.Actions;
using Agents.Controller.Interface;
using Agents.Facade;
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

        public override void CollectObservations(VectorSensor sensor)
        {
            _agentController.CollectObservations(sensor);
        }

        public override void OnActionReceived(ActionBuffers actions)
        {
            //TODO: добавить сюда изменение RewardContext и начисление наград
            AgentAction agentAction = new(actions);
            _agentController.ExecuteAction(agentAction);
        }
    }
}