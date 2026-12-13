using UniRx;

namespace Agents.Model.Interface
{
    public interface IAgentModel
    {
        public IReadOnlyReactiveProperty<float> Speed { get; }
        public IReadOnlyReactiveProperty<float> MaxSpeed { get; }
        public IReadOnlyReactiveProperty<float> RemainingUsesAbility { get; }
        public IReadOnlyReactiveProperty<float> MaxUsesAbility { get; }
        public IReadOnlyReactiveProperty<float> TimeAbilityExecution { get; }
    }
}