using Agents.Actions;
using Training.Lessons.Actions;
using Training.Lessons.Rewards;
using Training.Lessons.Scenario.Interface;
using Unity.MLAgents.Sensors;

namespace Agents.Controller.Interface
{
    public interface IAgentController
    {
        IAgentState State { get; }

        void ApplyRewardProfile(RewardProfile profile);
        void CollectObservations(VectorSensor sensor);
        void ExecuteAction(AgentAction action);

        /// <summary>
        /// Вычисляет RewardContext и плотную награду за фактическое перемещение
        /// с предыдущего шага. Вызывается в начале OnActionReceived.
        /// </summary>
        void PrepareStep();

        /// <summary>
        /// Сбрасывает состояние агента, RewardContext и незавершённые действия.
        /// </summary>
        void ResetForEpisode();
    }
}
