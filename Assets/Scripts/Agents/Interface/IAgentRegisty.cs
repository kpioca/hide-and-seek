using System.Collections.Generic;
using Agents.Facade;
using Unity.MLAgents;

namespace Agents
{
    public interface IAgentRegisty
    {
        IReadOnlyList<EntityFacade> AllSeekerAgents { get; }
        IReadOnlyList<EntityFacade>  AllHiderAgents { get; }
        IReadOnlyList<EntityFacade> CurrentHiderAgents { get; }
        
        SimpleMultiAgentGroup HiderGroup { get; }
        SimpleMultiAgentGroup SeekerGroup { get; }

        void Clear();
        void RegisterHider(EntityFacade agent);
        void UnRegisterHider(EntityFacade agent);
        void RegisterSeeker(EntityFacade agent);
    }
}