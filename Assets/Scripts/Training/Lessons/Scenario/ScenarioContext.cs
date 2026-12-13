using System.Collections.Generic;
using Agents;
using Training.Environment.Interface;
using Training.Generation.Model;
using Training.Lessons.Actions;
using Training.Lessons.Parameters;
using Training.Lessons.Rewards;
using Training.Lessons.Scenario.Interface;
using Training.Lessons.Scenario.Observations.Data;
using UnityEngine;
using Zenject;

namespace Training.Lessons.Scenario
{
    public sealed class ScenarioContext: IReadOnlyScenarioContext
    {
        [Inject] private IAgentRegisty _agentRegistry;
        
        public float TimeStart { get; private set; }
        public IReadOnlyList<IAgentState> Agents => _agentRegistry.AllAgents;
        
        public ObservationProfile ObservationProfile { get; set; }
        public ActionProfile ActionProfile { get; set; }
        public RewardProfile RewardProfile { get; set; }
        
        public void SetCurrentTime()
        {
            TimeStart = Time.time;
        }
        
    }
}