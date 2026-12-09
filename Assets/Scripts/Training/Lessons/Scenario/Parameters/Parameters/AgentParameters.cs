using System;

namespace Training.Lessons.Parameters
{
    [Serializable]
    public class AgentParameters
    {
        public int AmountSeekers { get; set; }
        public int AmountHiders { get; set; }
        
        public float RayLength { get; set; }
        public float RayAngle { get; set; }
        public int RayCount { get; set; }
    }
}