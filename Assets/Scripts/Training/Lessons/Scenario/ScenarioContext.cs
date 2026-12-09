using System.Collections.Generic;
using Training.Environment.Interface;
using Training.Generation.Model;
using Training.Lessons.Actions;
using Training.Lessons.Parameters;
using Training.Lessons.Rewards;

namespace Training.Lessons.Scenario
{
    public sealed class ScenarioContext
    {
        public float TimeStartEpisode { get; }
        public ActionProfile ActionProfile { get; }
        public RewardProfile RewardProfile { get; }
        public IReadOnlyList<AgentState> Agents { get; }
        
    }
}