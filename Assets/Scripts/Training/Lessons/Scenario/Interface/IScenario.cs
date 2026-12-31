using System;
using Training.Lessons.Parameters;
using Training.Lessons.Scenario.Observations.Enum;
using UnityEngine;

namespace Training.Lessons.Scenario.Interface
{
    /// <summary>
    /// Сценарий хранит только свои правила: цель, условие завершения и результат.
    /// Наблюдения и маски действий остаются у агента и его Observation/Action профилей.
    /// </summary>
    public interface IScenario
    {
        ScenarioConfiguration Configuration { get; }
        bool HasActiveTarget { get; }
        ScenarioTargetType TargetType { get; }
        Vector3 TargetPosition { get; }
        float TargetReachRadius { get; }

        void Begin(Guid agentId, Vector3 targetPosition);

        /// <summary>
        /// Проверяет достижение цели и при первом срабатывании меняет IAgentState,
        /// публикует событие награды и возвращает результат завершения.
        /// </summary>
        bool TryCompleteStep(Guid agentId, Vector3 position, out ScenarioResult result);

        ScenarioResult EvaluateResult(bool timeExpired);
    }
}
