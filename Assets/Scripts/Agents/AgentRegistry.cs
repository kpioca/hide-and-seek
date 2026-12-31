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
        public SimpleMultiAgentGroup HiderGroup { get; private set; } = new();
        public SimpleMultiAgentGroup SeekerGroup { get; private set; } = new();

        public void Clear()
        {
            foreach (var agent in AllSeekerAgents)
                SeekerGroup.UnregisterAgent(agent.Agent);
            foreach (var agent in _currentHiderAgents.ToArray())
                HiderGroup.UnregisterAgent(agent.Agent);
            _allAgents.Clear();
            _allSeekerAgents.Clear();
            _allHiderAgents.Clear();
            _currentHiderAgents.Clear();
        }
        
        public void RegisterHider(AgentFacade agent)
        {
            bool isNewHider = !_currentHiderAgents.Contains(agent);
            if(!_allAgents.Contains(agent))
                _allAgents.Add(agent);
            if(!_allHiderAgents.Contains(agent))
                _allHiderAgents.Add(agent);
            if(isNewHider)
                _currentHiderAgents.Add(agent);
            
            if (isNewHider)
                HiderGroup.RegisterAgent(agent.Agent);
        }

        public void RegisterSeeker(AgentFacade agent)
        {
            bool isNewSeeker = !_allSeekerAgents.Contains(agent);
            if(!_allAgents.Contains(agent))
                _allAgents.Add(agent);
            if(isNewSeeker)
                _allSeekerAgents.Add(agent);
            
            if (isNewSeeker)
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
