using System;

namespace Training.Lessons.Rewards.Interface
{
    /// <summary>
    /// Событие награды, которое относится к конкретному агенту.
    /// Позволяет нескольким агентам пользоваться общим источником событий.
    /// </summary>
    public interface IAgentRewardEvent
    {
        Guid AgentId { get; }
    }
}
