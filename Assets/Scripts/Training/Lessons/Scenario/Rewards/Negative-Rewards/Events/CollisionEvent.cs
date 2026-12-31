using System;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards.Negative_Rewards
{
    public readonly struct CollisionEvent : IAgentRewardEvent
    {
        public Guid AgentId { get; }

        public CollisionEvent(Guid agentId)
        {
            AgentId = agentId;
        }
    }
}
