using System;
using System.Linq;
using Agents;
using Agents.Enum;
using Logging.Interfaces;
using Systems.Timer;
using Training.Environment.Interface;
using Training.Lessons.Scenario;
using Training.Lessons.Scenario.Enum;
using Training.Lessons.Scenario.Interface;
using Unity.MLAgents;
using UnityEngine;
using Zenject;
using ILogger = Logging.Interfaces.ILogger;

namespace Training.Environment
{
    public sealed class EpisodeManager: IEpisodeManager
    {
        public const string ScenarioIdParameter = "scenario_id";

        [Inject] private ILogger _logger;
        [Inject] private EnvironmentController _environmentController;
        [Inject] private IAgentRegisty _agentRegistry;
        [Inject] private IScenarioFactory _scenarioFactory;
        [Inject] private ITimerController _timerController;
        [Inject] private ScenarioContext _scenarioContext;

        private bool _isFinished = true;
        private bool _timerSubscribed;

        public ScenarioResult LastResult { get; private set; }

        public void BeginEpisode()
        {
            if (!_isFinished)
                return;

            if (!_timerSubscribed && _timerController != null)
            {
                _timerController.TimeExpired += TimeExpired;
                _timerSubscribed = true;
            }

            IScenario scenario = ChooseScenario();
            if (scenario == null)
            {
                _isFinished = true;
                _logger.LogError(this, "Не удалось выбрать сценарий эпизода", Logging.LogTag.AGENT_INFO);
                return;
            }

            _isFinished = false;
            try
            {
                _environmentController.BeginEpisode(scenario);
            }
            catch (Exception exception)
            {
                _isFinished = true;
                _logger.LogError(this,
                    $"Не удалось начать эпизод сценария [{scenario.Configuration.name}]: {exception}",
                    Logging.LogTag.AGENT_INFO);
                _environmentController.EndEpisode();
                throw;
            }
        }

        private IScenario ChooseScenario()
        {
            const ScenarioID firstLevel = ScenarioID.Seeker_Navigation_BasicOrientation_L01;
            ScenarioID scenarioID = firstLevel;
            try
            {
                var environmentParameters = Academy.Instance != null
                    ? Academy.Instance.EnvironmentParameters
                    : null;
                if (environmentParameters != null)
                {
                    float parameterValue = environmentParameters.GetWithDefault(
                        ScenarioIdParameter, (float)firstLevel);
                    scenarioID = (ScenarioID)Mathf.RoundToInt(parameterValue);
                }
            }
            catch (Exception exception)
            {
                _logger.LogWarning(this,
                    $"Параметр среды {ScenarioIdParameter} недоступен, используется {firstLevel}: {exception.Message}",
                    Logging.LogTag.AGENT_INFO);
            }

            if (!Enum.IsDefined(typeof(ScenarioID), scenarioID))
            {
                _logger.LogError(this,
                    $"ID сценария [{scenarioID}] не объявлен в ScenarioID",
                    Logging.LogTag.AGENT_INFO);
                return null;
            }

            try
            {
                return _scenarioFactory.CreateScenario(scenarioID);
            }
            catch (Exception exception)
            {
                _logger.LogError(this,
                    $"Сценарий [{scenarioID}] не удалось создать: {exception.Message}",
                    Logging.LogTag.AGENT_INFO);
                return null;
            }
        }

        public bool TryCompleteByAgent(Guid agentId, Vector3 position)
        {
            if (_isFinished)
                return true;

            var scenario = _scenarioContext.CurrentScenario;
            if (scenario == null)
                return false;

            if (!scenario.TryCompleteStep(agentId, position, out var result))
                return false;

            FinishEpisode(result, "agent reached target");
            return true;
        }

        public void HidersWon()
        {
            if (_isFinished)
                return;

            _agentRegistry.HiderGroup.SetGroupReward(1f);
            _agentRegistry.SeekerGroup.SetGroupReward(-1f);
            FinishEpisode(ScenarioResult.Success(Team.Hider, "Hiders won"), "hiders won");
        }
        
        public void SeekersWon()
        {
            if (_isFinished)
                return;

            _agentRegistry.HiderGroup.SetGroupReward(-1f);
            _agentRegistry.SeekerGroup.SetGroupReward(1f);
            FinishEpisode(ScenarioResult.Success(Team.Seeker, "Seekers won"), "seekers won");
        }

        public void TimeExpired()
        {
            if (_isFinished)
                return;

            var scenario = _scenarioContext.CurrentScenario;
            var result = scenario != null
                ? scenario.EvaluateResult(timeExpired: true)
                : ScenarioResult.Failure(null, "Время вышло без активного сценария");
            FinishEpisode(result, "time expired");
        }

        private void FinishEpisode(ScenarioResult result, string reason)
        {
            if (_isFinished)
                return;

            _isFinished = true;
            LastResult = result;
            _logger.Log(this,
                $"Эпизод завершён ({reason}): success={result.IsSuccess}, message={result.MessageReason}",
                Logging.LogTag.AGENT_INFO);

            var participants = _agentRegistry.AllAgents.ToList();
            _environmentController.EndEpisode();

            foreach (var participant in participants)
                participant.Agent.EndEpisode();

            // EndEpisode у EnvironmentAgent запускает OnEpisodeBegin и тем самым
            // открывает следующий эпизод штатным путём ML-Agents.
        }
    }
}
