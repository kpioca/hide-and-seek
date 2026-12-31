using System;
using Agents;
using Logging.Interfaces;
using Systems.Spawn;
using Systems.Timer;
using Training.Environment.Interface;
using Training.Generation.Interface;
using Training.Generation.Model;
using Training.Lessons.Scenario;
using Training.Lessons.Scenario.Interface;
using UnityEngine;
using Zenject;
using ILogger = Logging.Interfaces.ILogger;

namespace Training.Environment
{
    public class EnvironmentController: MonoBehaviour, IEnvironmentController
    {
        [Inject] private IMapGenerator _mapGenerator;
        [Inject] private ITimerController _timerController;
        [Inject] private IAgentRegisty _agentRegistry;
        [Inject] private GridMap _gridMap;
        [Inject] private ScenarioContext _scenarioContext;
        [Inject] private IAgentSpawnFactory _agentSpawnFactory;
        [Inject] private IEpisodeManager _episodeManager;
        [Inject] private ILogger _logger;
        
        private bool _isEpisodeRunning;

        private void Start()
        {
            // Агента больше нет на сцене, поэтому первый эпизод запускает сама среда.
            // Следующие эпизоды по-прежнему открываются через OnEpisodeBegin агента.
            _episodeManager.BeginEpisode();
        }

        public void BeginEpisode(IScenario scenario)
        {
            if (_isEpisodeRunning)
            {
                _logger.LogWarning(this, "Эпизод уже запущен; повторный BeginEpisode проигнорирован",
                    Logging.LogTag.AGENT_INFO);
                return;
            }

            if (scenario == null)
                throw new ArgumentNullException(nameof(scenario));

            var configuration = scenario.Configuration;
            configuration.Validate();
            _isEpisodeRunning = true;

            _scenarioContext.BeginScenario(scenario);
            _mapGenerator.GenerateMap(configuration.MapGenerationSettings);
            SpawnAgents(scenario, configuration);
        }

        private void SpawnAgents(IScenario scenario, Training.Lessons.Parameters.ScenarioConfiguration configuration)
        {
            var seeker = _agentSpawnFactory.SpawnSeeker(configuration);
            Vector3 targetPosition = SelectTargetPosition(seeker.Transform.position);

            scenario.Begin(seeker.ID, targetPosition);
            _timerController.StartTimer(configuration.DurationEpisode);
        }

        private Vector3 SelectTargetPosition(Vector3 spawnPosition)
        {
            var targetCell = new Vector2Int(
                _gridMap.GridRect.MaxX - 1,
                _gridMap.GridRect.MaxY - 1);
            if (!_gridMap.IsOccupied(targetCell))
                throw new InvalidOperationException(
                    "Выбранная клетка цели не входит в проходимую область карты.");

            Vector3 targetFloor = _gridMap.GetWorldFloorPosition(targetCell);
            return new Vector3(targetFloor.x, spawnPosition.y, targetFloor.z);
        }

        public void EndEpisode()
        {
            if (!_isEpisodeRunning)
                return;

            _isEpisodeRunning = false;
            _timerController.StopTimer();
            _mapGenerator.Clear();
            _agentRegistry.Clear();
            _scenarioContext.EndScenario();
        }
    }
}
