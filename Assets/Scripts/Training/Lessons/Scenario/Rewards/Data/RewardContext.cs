using Training.Lessons.Rewards.Interface;
using UnityEngine;

namespace Training.Lessons.Rewards
{
    public class RewardContext: IReadOnlyRewardContext
    {
        public Vector3 OldPosition { get; set; }
        public Vector3 Position { get; set; }
        public Vector3 TargetPosition { get; set; }
        public bool ReachedTarget { get; set; }
        public bool Collided { get; set; }
    }
}