using System;
using Logging;
using Logging.Interfaces;
using Training.Lessons.Parameters.Interface;
using Training.Lessons.Rewards.Events;
using Training.Lessons.Scenario.Enum;
using Training.Lessons.Scenario.Interface;
using Training.Lessons.Scenario.Scenaries.Seeker;
using Zenject;

namespace Training.Lessons.Scenario
{
    /// <summary>
    /// Логика создания сценария конкретного ID.
    /// </summary>
    public class ScenarioFactory: IScenarioFactory
    {
        [Inject] private IScenarioConfigurationRepository _configurationRepository;
        [Inject] private ScenarioContext _context;
        [Inject] private ScenarioRewardEventCaller _rewardEvents;
        [Inject] private ILogger _logger;
        
        public IScenario CreateScenario(ScenarioID scenarioID)
        {
            var configuration = _configurationRepository.Get(scenarioID);
            if (configuration == null)
                throw new InvalidOperationException(
                    $"Для сценария [{scenarioID}] не найдена конфигурация.");

            configuration.Validate();
            IScenario scenario = scenarioID switch
            {
                ScenarioID.SeekerNavigation or
                ScenarioID.SeekerNavigationMedium or
                ScenarioID.SeekerNavigationLarge => new SeekerNavigationScenario(
                    configuration, _context, _rewardEvents, _logger),
                _ => throw new NotSupportedException(
                    $"Сценарий [{scenarioID}] не поддерживается ScenarioFactory.")
            };

            _logger.Log(this,
                $"Создан сценарий [{scenarioID}] с длительностью {configuration.DurationEpisode} с",
                LogTag.AGENT_INFO);
            return scenario;
        }
    }
}
