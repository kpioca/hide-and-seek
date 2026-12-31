using System;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards.Positive_Rewards.Events
{
    public readonly struct TargetReachedEvent : IAgentRewardEvent
    {
        public Guid AgentId { get; }
        public float ElapsedTime { get; }

        public TargetReachedEvent(Guid agentId, float elapsedTime)
        {
            AgentId = agentId;
            ElapsedTime = elapsedTime;
        }
    }
}
