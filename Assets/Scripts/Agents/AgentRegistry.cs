using System.Collections.Generic;
using Agents.Facade;
using Unity.MLAgents;

namespace Agents
{
    public class AgentRegistry: IAgentRegisty
    {
        private List<EntityFacade> _allSeekerAgents = new();
        public IReadOnlyList<EntityFacade> AllSeekerAgents => _allSeekerAgents;
        private List<EntityFacade> _allHiderAgents = new();
        public IReadOnlyList<EntityFacade> AllHiderAgents => _allHiderAgents;
        private List<EntityFacade> _currentHiderAgents = new();
        public IReadOnlyList<EntityFacade> CurrentHiderAgents => _currentHiderAgents;
        public SimpleMultiAgentGroup HiderGroup { get; private set; }
        public SimpleMultiAgentGroup SeekerGroup { get; private set; }

        public void Clear()
        {
            foreach (var agent in AllSeekerAgents)
                SeekerGroup.UnregisterAgent(agent.Agent);
            foreach (var agent in CurrentHiderAgents)
                HiderGroup.UnregisterAgent(agent.Agent);
            _allSeekerAgents.Clear();
            _allHiderAgents.Clear();
            _currentHiderAgents.Clear();
        }
        
        public void RegisterHider(EntityFacade agent)
        {
            if(!_allHiderAgents.Contains(agent))
                _allHiderAgents.Add(agent);
            if(!_currentHiderAgents.Contains(agent))
                _currentHiderAgents.Add(agent);
            
            HiderGroup.RegisterAgent(agent.Agent);
        }

        public void RegisterSeeker(EntityFacade agent)
        {
            if(!_allSeekerAgents.Contains(agent))
                _allSeekerAgents.Add(agent);
            
            SeekerGroup.RegisterAgent(agent.Agent);
        }

        public void UnRegisterHider(EntityFacade agent)
        {
            HiderGroup.UnregisterAgent(agent.Agent);
            _currentHiderAgents.Remove(agent);
        }
    }
}