using System;
using Agents;
using Logging.Interfaces;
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
        [SerializeField] private SeekerView _seeker;

        [Inject] private IMapGenerator _mapGenerator;
        [Inject] private ITimerController _timerController;
        [Inject] private IAgentRegisty _agentRegistry;
        [Inject] private GridMap _gridMap;
        [Inject] private ScenarioContext _scenarioContext;
        [Inject] private ILogger _logger;
        
        private bool _isEpisodeRunning;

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
            if (_seeker == null)
                throw new InvalidOperationException("В EnvironmentController не назначен SeekerView.");

            var configuration = scenario.Configuration;
            configuration.Validate();
            _isEpisodeRunning = true;

            _scenarioContext.BeginScenario(scenario);
            _mapGenerator.GenerateMap(configuration.MapGenerationSettings);
            PlaceSeeker(scenario, configuration);
        }

        private void PlaceSeeker(IScenario scenario, Training.Lessons.Parameters.ScenarioConfiguration configuration)
        {
            int minX = _gridMap.GridRect.X;
            int minY = _gridMap.GridRect.Y;
            int maxX = _gridMap.GridRect.MaxX - 1;
            int maxY = _gridMap.GridRect.MaxY - 1;
            if (maxX - minX < 4 || maxY - minY < 4)
                throw new InvalidOperationException(
                    $"Карта слишком мала для навигации: {_gridMap.GridRect.Width}x{_gridMap.GridRect.Height}");

            var spawnCell = new Vector2Int(minX + 2, minY + 2);
            var targetCell = new Vector2Int(maxX - 1, maxY - 1);
            if (!_gridMap.IsOccupied(spawnCell) || !_gridMap.IsOccupied(targetCell))
                throw new InvalidOperationException(
                    "Выбранные клетки спавна или цели не входят в проходимую область карты.");

            Vector2 spawnFloor = _gridMap.GetScaledFloorCell(spawnCell);
            Vector2 targetFloor = _gridMap.GetScaledFloorCell(targetCell);
            Vector3 spawnPosition = new Vector3(spawnFloor.x, _seeker.transform.position.y, spawnFloor.y);
            Vector3 targetPosition = new Vector3(targetFloor.x, spawnPosition.y, targetFloor.y);

            _seeker.transform.position = spawnPosition;
            _seeker.transform.rotation = Quaternion.identity;
            if (_seeker.Rigidbody != null)
            {
                _seeker.Rigidbody.position = spawnPosition;
                _seeker.Rigidbody.linearVelocity = Vector3.zero;
                _seeker.Rigidbody.angularVelocity = Vector3.zero;
            }

            _seeker.Facade.ResetForEpisode();
            _agentRegistry.RegisterSeeker(_seeker.Facade);
            _seeker.Facade.ApplyObservationProfile(configuration.ObservationProfile);
            _seeker.Facade.ApplyRewardProfile(configuration.RewardProfile);

            scenario.Begin(_seeker.Facade.State.ID, targetPosition);
            _timerController.StartTimer(configuration.DurationEpisode);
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
