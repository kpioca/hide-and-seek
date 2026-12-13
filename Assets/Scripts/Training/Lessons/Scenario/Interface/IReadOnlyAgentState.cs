using System;
using Agents.Enum;

namespace Training.Lessons.Scenario.Interface
{
    public interface IReadOnlyAgentState
    {
        Guid ID { get; }
        Team Team { get; }
        bool IsAlive { get; }
        bool IsTargetReached { get; }
        int AmountReachedTargets { get; }
    }
}