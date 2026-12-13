using System;
using UnityEngine;

namespace Training.Lessons.Parameters
{
    [Serializable]
    public class AgentParameters
    {
        [field: SerializeField] public int AmountSeekers { get; private set; }
        [field: SerializeField] public int AmountHiders { get; private set; }
        
        [field: SerializeField] public float RayLength { get; private set; }
        [field: SerializeField] public float RayAngle { get; private set; }
        [field: SerializeField] public int RayCount { get; private set; }
    }
}