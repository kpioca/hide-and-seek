using Agents.Controller.Interface;
using Agents.Facade;
using Unity.MLAgents;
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
        
        [Inject] private IAgentController _agentController;

        public override void CollectObservations(VectorSensor sensor)
        {
            _agentController.CollectObservations(sensor);
        }
    }
}