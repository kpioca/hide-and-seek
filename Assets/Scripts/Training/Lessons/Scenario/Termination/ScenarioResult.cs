using Agents.Enum;
using JetBrains.Annotations;

namespace Training.Lessons.Scenario
{
    public readonly struct ScenarioResult
    {
        public bool IsSuccess { get; }
        [CanBeNull] public string MessageReason { get; }
        public Team? WinningTeam { get; }

        public ScenarioResult(bool isSuccess, Team? team = null, [CanBeNull] string messageReason = null)
        {
            IsSuccess = isSuccess;
            WinningTeam = team;
            MessageReason = messageReason;
        }
        
        public static ScenarioResult Success(Team? team = null, [CanBeNull] string messageReason = null) => new(true,team, messageReason);
        public static ScenarioResult Failure(Team? team = null, [CanBeNull] string messageReason = null) => new(false,team, messageReason);
    }
}