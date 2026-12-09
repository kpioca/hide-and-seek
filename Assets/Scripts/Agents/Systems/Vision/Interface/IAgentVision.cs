using System;
using UnityEngine;

namespace Agents.Systems.Vision.Interface
{
    public interface IAgentVision
    {
        /// <summary>
        /// Параметр - расстояние до обнаруженной цели
        /// </summary>
        event Action<Vector2[]> TargetsDetected;
    }
}