using System;
using Agents.Enum;
using Training.Lessons.Scenario.Interface;

namespace Training.Lessons.Scenario
{
    public class AgentState: IAgentState, IReadOnlyAgentState
    {
        public Guid ID { get; }
        public Team Team { get; }
        public bool IsAlive { get; set; }
        public bool IsTargetReached { get; set; }
        public int AmountReachedTargets { get; set; }
        
        public AgentState(Team team, bool isAlive = true, bool isTargetReached = false, int amountReachedTargets = 0)
        {
            ID = Guid.NewGuid();
            Team = team;
            IsAlive = isAlive;
            IsTargetReached = isTargetReached;
            AmountReachedTargets = amountReachedTargets;
        }
    }
}