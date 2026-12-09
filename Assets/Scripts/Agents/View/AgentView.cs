using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace Agents
{
    public class AgentView: Agent
    {
        [field: SerializeField] public Transform Model { get; set; }
        [field: SerializeField] public Rigidbody Rigidbody { get; set; }
        [field: SerializeField] public RayPerceptionSensorComponent3D RaySensor { get; set; }
    }
}