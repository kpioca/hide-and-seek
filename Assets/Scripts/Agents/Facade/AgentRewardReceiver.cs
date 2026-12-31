using System;
using Training.Lessons.Rewards.Interface;
using Unity.MLAgents;

namespace Agents.Facade
{
    public sealed class AgentRewardReceiver : IRewardReceiver
    {
        private readonly Agent _agent;

        public AgentRewardReceiver(Agent agent)
        {
            _agent = agent ?? throw new ArgumentNullException(nameof(agent));
        }

        public void AddReward(float increment)
        {
            _agent.AddReward(increment);
        }

        public void SetReward(float reward)
        {
            _agent.SetReward(reward);
        }
    }
}
