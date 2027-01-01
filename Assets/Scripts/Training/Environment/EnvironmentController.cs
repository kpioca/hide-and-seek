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
        [SerializeField] private Camera _overviewCamera;
        [Inject] private IMapGenerator _mapGenerator;
        [Inject] private ITimerController _timerController;
        [Inject] private IAgentRegisty _agentRegistry;
        [Inject] private GridMap _gridMap;
        [Inject] private ScenarioContext _scenarioContext;
        [Inject] private IAgentSpawnFactory _agentSpawnFactory;
        [Inject] private IEpisodeManager _episodeManager;
        [Inject] private ILogger _logger;
        
        private bool _isEpisodeRunning;
        private LineRenderer _targetMarker;
        private Material _markerMaterial;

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
            FrameOverview();
            SpawnAgents(scenario, configuration);
        }

        private void FrameOverview()
        {
            if (_overviewCamera == null)
                return;

            var (min, max) = GetRoomCorners();
            var center = (min + max) * 0.5f;
            _overviewCamera.transform.SetPositionAndRotation(center + Vector3.up * 30f,
                Quaternion.Euler(90f, 0f, 0f));
            _overviewCamera.orthographic = true;
            _overviewCamera.orthographicSize = Mathf.Max(max.z - min.z,
                (max.x - min.x) / Mathf.Min(1f, _overviewCamera.aspect)) * 0.55f;
        }

        private void SpawnAgents(IScenario scenario, Training.Lessons.Parameters.ScenarioConfiguration configuration)
        {
            var (spawn, rotation, targetFloor) = SelectPlacement(configuration);
            var seeker = _agentSpawnFactory.SpawnSeeker(configuration, spawn, rotation);
            var targetPosition = new Vector3(targetFloor.x, seeker.Transform.position.y, targetFloor.z);

            scenario.Begin(seeker.ID, targetPosition);
            ShowTarget(targetFloor, configuration.TargetReachRadius);
            _timerController.StartTimer(configuration.DurationEpisode);
        }

        private (Vector3 spawn, Quaternion rotation, Vector3 target) SelectPlacement(
            Training.Lessons.Parameters.ScenarioConfiguration configuration)
        {
            const float clearance = 1f;
            var (gridMin, gridMax) = GetRoomCorners();
            var center = (gridMin + gridMax) * 0.5f;
            var min = gridMin + new Vector3(clearance, 0, clearance);
            var max = gridMax - new Vector3(clearance, 0, clearance);
            int block = configuration.OrientationBlock;
            var distance = configuration.TargetDistance;
            if (block == 0)
                return (center, Quaternion.identity, center + Vector3.forward * distance.x);

            bool randomPose = block == 3;
            float yaw = randomPose ? UnityEngine.Random.Range(0f, 360f) : 0f;
            float sector = block == 1 ? 90f : 180f;
            for (int attempt = 0; attempt < 256; attempt++)
            {
                var spawn = randomPose
                    ? new Vector3(UnityEngine.Random.Range(min.x, max.x), center.y,
                        UnityEngine.Random.Range(min.z, max.z))
                    : center;
                float azimuth = yaw + UnityEngine.Random.Range(-sector, sector);
                var target = spawn + Quaternion.Euler(0, azimuth, 0) * Vector3.forward *
                    UnityEngine.Random.Range(distance.x, distance.y);
                if (target.x >= min.x && target.x <= max.x && target.z >= min.z && target.z <= max.z)
                    return (spawn, Quaternion.Euler(0, yaw, 0), target);
            }

            throw new InvalidOperationException($"[{configuration.name}] Не удалось разместить цель в комнате.");
        }

        private (Vector3 min, Vector3 max) GetRoomCorners()
        {
            var bounds = _gridMap.GridRect;
            var min = _gridMap.GetWorldFloorPosition(new Vector2Int(bounds.X, bounds.Y));
            var max = _gridMap.GetWorldFloorPosition(new Vector2Int(bounds.MaxX, bounds.MaxY));
            // Tile pivots sit at the bottom-right corner (see GridWallBuilder).
            var offset = Vector3.left * _gridMap.GridCellSpacing;
            return (min + offset, max + offset);
        }

        private void ShowTarget(Vector3 floor, float radius)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                return;
            if (_targetMarker == null)
            {
                var shader = Shader.Find("Sprites/Default");
                if (shader == null)
                    return;
                _markerMaterial = new Material(shader);
                var marker = new GameObject("Navigation Target");
                marker.transform.SetParent(transform, false);
                _targetMarker = marker.AddComponent<LineRenderer>();
                _targetMarker.sharedMaterial = _markerMaterial;
                _targetMarker.loop = true;
                _targetMarker.positionCount = 48;
                _targetMarker.startColor = _targetMarker.endColor = new Color(0.15f, 1f, 0.65f);
                _targetMarker.startWidth = _targetMarker.endWidth = 0.12f;
                _targetMarker.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            for (int i = 0; i < _targetMarker.positionCount; i++)
            {
                float angle = 2f * Mathf.PI * i / _targetMarker.positionCount;
                _targetMarker.SetPosition(i, floor + new Vector3(Mathf.Cos(angle) * radius,
                    0.12f, Mathf.Sin(angle) * radius));
            }
            _targetMarker.enabled = true;
        }

        private void OnDestroy()
        {
            if (_markerMaterial != null)
                Destroy(_markerMaterial);
        }

        public void EndEpisode()
        {
            if (!_isEpisodeRunning)
                return;

            _isEpisodeRunning = false;
            _timerController.StopTimer();
            if (_targetMarker != null)
                _targetMarker.enabled = false;
            _mapGenerator.Clear();
            _agentRegistry.Clear();
            _scenarioContext.EndScenario();
        }
    }
}
