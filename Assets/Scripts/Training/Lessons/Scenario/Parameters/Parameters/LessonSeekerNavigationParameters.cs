using System.Numerics;

namespace Training.Lessons.Parameters
{
    public struct LessonSeekerNavigationParameters
    {
        /// <summary>
        /// Ширина карты (в клетках)
        /// </summary>
        public int MapWidth { get; set; }
        /// <summary>
        /// Высота карты (в клетках)
        /// </summary>
        public int MapHeight { get; set; }
        
        public Vector3 TargetLocalPosition { get; set; }
        
        public float InitialLocalRotation { get; set; }
        public bool IsInitialLocalRotationRandom { get; set; }
        public Vector3 InitialLocalPosition { get; set; }
        
        public float AgentSpeed { get; set; }

        #region Поле зрения

        public float RayLength { get; set; }
        public float RayAngle { get; set; }
        public int RayCount { get; set; }

        #endregion
    }
}