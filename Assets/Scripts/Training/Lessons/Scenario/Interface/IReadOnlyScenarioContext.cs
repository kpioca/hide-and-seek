using System.Collections.Generic;
using Training.Lessons.Actions;
using Training.Lessons.Rewards;
using Training.Lessons.Scenario.Observations.Data;

namespace Training.Lessons.Scenario.Interface
{
    public interface IReadOnlyScenarioContext
    {
        float TimeStart { get; }
        ObservationProfile ObservationProfile { get; }
        ActionProfile ActionProfile { get; }
        RewardProfile RewardProfile { get; }
        public IReadOnlyList<IAgentState> Agents { get; }
    }
}