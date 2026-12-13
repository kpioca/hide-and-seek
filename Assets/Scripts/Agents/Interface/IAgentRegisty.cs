using System.Collections.Generic;
using Agents.Facade;
using Unity.MLAgents;

namespace Agents
{
    public interface IAgentRegisty
    {
        IReadOnlyList<AgentFacade> AllAgents { get; }
        IReadOnlyList<AgentFacade> AllSeekerAgents { get; }
        IReadOnlyList<AgentFacade>  AllHiderAgents { get; }
        IReadOnlyList<AgentFacade> CurrentHiderAgents { get; }
        
        SimpleMultiAgentGroup HiderGroup { get; }
        SimpleMultiAgentGroup SeekerGroup { get; }

        void Clear();
        void RegisterHider(AgentFacade agent);
        void UnRegisterHider(AgentFacade agent);
        void RegisterSeeker(AgentFacade agent);
    }
}