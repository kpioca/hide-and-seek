using System;
using System.Linq;
using Logging.Interfaces;
using Training.Lessons.Parameters;
using Training.Lessons.Rewards.Events;
using Training.Lessons.Scenario.Interface;
using Training.Lessons.Scenario.Observations.Enum;
using Training.Lessons.Scenario.Result_Evaluator;
using Training.Lessons.Scenario.Termination.Interface;
using Training.Lessons.Scenario.Termination_Conditions;
using UnityEngine;
using ILogger = Logging.Interfaces.ILogger;

namespace Training.Lessons.Scenario.Scenaries.Seeker
{
    /// <summary>
    /// Первый учебный сценарий: один ищущий должен дойти до цели за отведённое время.
    /// </summary>
    public sealed class SeekerNavigationScenario : IScenario
    {
        private readonly ScenarioContext _context;
        private readonly ScenarioRewardEventCaller _rewardEvents;
        private readonly ILogger _logger;

        private Guid _agentId;
        private bool _started;
        private bool _reached;
        private IScenarioResultEvaluator _resultEvaluator;

        public ScenarioConfiguration Configuration { get; }
        public bool HasActiveTarget => _started && !_reached;
        public ScenarioTargetType TargetType =>
            HasActiveTarget ? ScenarioTargetType.Navigation : ScenarioTargetType.None;
        public Vector3 TargetPosition { get; private set; }
        public float TargetReachRadius => Configuration.TargetReachRadius;

        public SeekerNavigationScenario(
            ScenarioConfiguration configuration,
            ScenarioContext context,
            ScenarioRewardEventCaller rewardEvents,
            ILogger logger)
        {
            Configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _rewardEvents = rewardEvents ?? throw new ArgumentNullException(nameof(rewardEvents));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Begin(Guid agentId, Vector3 targetPosition)
        {
            _agentId = agentId;
            TargetPosition = targetPosition;
            _started = true;
            _reached = false;
            _resultEvaluator = new AgentReachedTargetEvaluator(agentId);
        }

        public bool TryCompleteStep(Guid agentId, Vector3 position, out ScenarioResult result)
        {
            result = default;
            if (!_started || _reached || agentId != _agentId)
                return false;

            float deltaX = position.x - TargetPosition.x;
            float deltaZ = position.z - TargetPosition.z;
            if (deltaX * deltaX + deltaZ * deltaZ > TargetReachRadius * TargetReachRadius)
                return false;

            var state = _context.Agents.FirstOrDefault(agent => agent.ID == agentId);
            if (state == null)
            {
                _logger.LogError(this, $"Не найдено состояние агента [{agentId}]", Logging.LogTag.AGENT_INFO);
                return false;
            }

            state.MarkTargetReached();
            _reached = true;
            _rewardEvents.NotifyTargetReached(agentId, Time.time - _context.TimeStart);
            result = _resultEvaluator.Evaluate(_context);
            return true;
        }

        public ScenarioResult EvaluateResult(bool timeExpired)
        {
            if (!_started || _resultEvaluator == null)
                return ScenarioResult.Failure(null, "Сценарий не был запущен");

            if (!_reached)
                return ScenarioResult.Failure(null, timeExpired ? "Время эпизода истекло" : "Цель не достигнута");

            return _resultEvaluator.Evaluate(_context);
        }
    }
}
