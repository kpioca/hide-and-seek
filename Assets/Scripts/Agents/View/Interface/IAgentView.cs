using Agents.Facade;
using UnityEngine;

namespace Agents.Agents
{
    public interface IAgentView
    {
        public AgentFacade Facade { get; }
    }
}