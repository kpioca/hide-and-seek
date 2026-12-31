using Training.Lessons.Rewards.Interface;
using UnityEngine;

namespace Training.Lessons.Rewards
{
    /// <summary>
    /// Данные необходимые для вычисления награды
    /// </summary>
    public class RewardContext: IReadOnlyRewardContext
    {
        public Vector3 OldPosition { get; set; }
        public Vector3 Position { get; set; }
        public Vector3 TargetPosition { get; set; }
        public bool HasTarget { get; set; }
        public bool ReachedTarget { get; set; }
        public bool Collided { get; set; }

        public void Reset(Vector3 position)
        {
            OldPosition = position;
            Position = position;
            TargetPosition = position;
            HasTarget = false;
            ReachedTarget = false;
            Collided = false;
        }
    }
}
