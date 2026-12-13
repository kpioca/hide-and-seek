using System.Collections.Generic;
using Agents.Facade;
using Unity.MLAgents;

namespace Agents
{
    public class AgentRegistry: IAgentRegisty
    {
        private List<AgentFacade> _allAgents = new();
        public IReadOnlyList<AgentFacade> AllAgents => _allAgents;
        private List<AgentFacade> _allSeekerAgents = new();
        public IReadOnlyList<AgentFacade> AllSeekerAgents => _allSeekerAgents;
        private List<AgentFacade> _allHiderAgents = new();
        public IReadOnlyList<AgentFacade> AllHiderAgents => _allHiderAgents;
        private List<AgentFacade> _currentHiderAgents = new();
        public IReadOnlyList<AgentFacade> CurrentHiderAgents => _currentHiderAgents;
        public SimpleMultiAgentGroup HiderGroup { get; private set; }
        public SimpleMultiAgentGroup SeekerGroup { get; private set; }

        public void Clear()
        {
            foreach (var agent in AllSeekerAgents)
                SeekerGroup.UnregisterAgent(agent.Agent);
            foreach (var agent in CurrentHiderAgents)
                HiderGroup.UnregisterAgent(agent.Agent);
            _allAgents.Clear();
            _allSeekerAgents.Clear();
            _allHiderAgents.Clear();
            _currentHiderAgents.Clear();
        }
        
        public void RegisterHider(AgentFacade agent)
        {
            if(!_allAgents.Contains(agent))
                _allAgents.Add(agent);
            if(!_allHiderAgents.Contains(agent))
                _allHiderAgents.Add(agent);
            if(!_currentHiderAgents.Contains(agent))
                _currentHiderAgents.Add(agent);
            
            HiderGroup.RegisterAgent(agent.Agent);
        }

        public void RegisterSeeker(AgentFacade agent)
        {
            if(!_allAgents.Contains(agent))
                _allAgents.Add(agent);
            if(!_allSeekerAgents.Contains(agent))
                _allSeekerAgents.Add(agent);
            
            SeekerGroup.RegisterAgent(agent.Agent);
        }

        public void UnRegisterHider(AgentFacade agent)
        {
            HiderGroup.UnregisterAgent(agent.Agent);
            _currentHiderAgents.Remove(agent);
            _allAgents.Remove(agent);
        }
    }
}