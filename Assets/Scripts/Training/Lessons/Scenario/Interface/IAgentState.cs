using System;
using Agents.Enum;

namespace Training.Lessons.Scenario.Interface
{
    public interface IAgentState: IReadOnlyAgentState
    {
        new bool IsAlive { get; set; }
        new bool IsTargetReached { get; set; }
        new int AmountReachedTargets { get; set; }
    }
}