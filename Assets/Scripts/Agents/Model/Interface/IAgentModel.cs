using UniRx;
using Training.Lessons.Scenario.Interface;

namespace Agents.Model.Interface
{
    public interface IAgentModel : IAgentState
    {
        public IReadOnlyReactiveProperty<float> Speed { get; }
        public IReadOnlyReactiveProperty<float> MaxSpeed { get; }
        public IReadOnlyReactiveProperty<float> RemainingUsesAbility { get; }
        public IReadOnlyReactiveProperty<float> MaxUsesAbility { get; }
        public IReadOnlyReactiveProperty<float> TimeAbilityExecution { get; }
    }
}
