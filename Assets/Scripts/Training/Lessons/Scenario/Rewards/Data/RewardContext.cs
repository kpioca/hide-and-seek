using UnityEngine;

namespace Training.Lessons.Rewards
{
    public readonly struct RewardContext
    {
        public Vector3 OldPosition { get; }
        public Vector3 Position { get; }
        public Vector3 TargetPosition { get; }
        public bool ReachedTarget { get; }
        public bool Collided { get; }
    }
}