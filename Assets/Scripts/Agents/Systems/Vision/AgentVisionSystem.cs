using System;
using System.Collections.Generic;
using System.Linq;
using Agents.Agents;
using Agents.Systems.Vision.Interface;
using Logging;
using Unity.MLAgents.Sensors;
using UnityEngine;
using Zenject;
using ILogger = Logging.Interfaces.ILogger;

namespace Agents.Systems.Vision
{
    public class AgentVisionSystem : MonoBehaviour, IAgentVision
    {
        [SerializeField] protected RayPerceptionSensorComponent3D _raySensor;
        [Inject] protected ILogger _logger;

        /// <summary>
        /// Параметр - расстояние до обнаруженной цели
        /// </summary>
        public event Action<Vector2[]> TargetsDetected;
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T">Тип цели</typeparam>
        protected void Raycast<T>() where T : IAgentView
        {
            // Получаем результат работы лучей
            var rayOutputs = RayPerceptionSensor.Perceive(_raySensor.GetRayPerceptionInput(), true).RayOutputs;

            Vector2 rayHitDirection;
            Dictionary<T, Vector2> detectedAgents = new();
            // Проходим по каждому лучу
            for (int i = 0; i < rayOutputs.Length; i++)
            {
                GameObject hitObject = rayOutputs[i].HitGameObject;
                if(hitObject != null && hitObject.TryGetComponent<T>(out T agent))
                {
                    rayHitDirection = rayOutputs[i].EndPositionWorld - rayOutputs[i].StartPositionWorld;
                    if (!detectedAgents.ContainsKey(agent) || rayHitDirection.magnitude < detectedAgents[agent].magnitude)
                        detectedAgents[agent] = rayHitDirection;
                    
                    _logger.Log(this,$"Обнаружен агент типа {typeof(T).Name}: {agent.Facade.ID}", LogTag.AGENT_INFO);
                }
            }
            
            if(detectedAgents.Count > 0)
                TargetsDetected?.Invoke(
                    detectedAgents
                        .Select(agent => agent.Value).ToArray()
                );
        }
    }
}

