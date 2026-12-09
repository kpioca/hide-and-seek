using System;
using Training.Lessons.Scenario.Termination_Conditions.Interface;

namespace Training.Lessons.Scenario.Termination_Conditions
{
    public sealed class AgentReachedTargetCondition: IScenarioTerminationCondition
    {
        private readonly Guid _agentId;
        
        public AgentReachedTargetCondition(Guid agentId)
        {
            _agentId = agentId;
        }
        
        public bool IsCompleted(ScenarioContext context)
        {
            foreach (var agent in context.Agents)
            {
                if (agent.ID == _agentId)
                    return agent.IsTargetReached;
            }
            return false;
        }
    }
}