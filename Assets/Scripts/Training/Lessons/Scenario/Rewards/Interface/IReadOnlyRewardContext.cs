using UnityEngine;

namespace Training.Lessons.Rewards.Interface
{
    public interface IReadOnlyRewardContext
    {
        Vector3 OldPosition { get; }
        Vector3 Position { get; }
        Vector3 TargetPosition { get; }
        bool HasTarget { get; }
        bool ReachedTarget { get; }
        bool Collided { get; }
    }
}
