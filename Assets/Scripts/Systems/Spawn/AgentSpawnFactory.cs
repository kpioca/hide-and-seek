using System;
using System.Linq;
using Agents;
using Agents.Facade;
using Training.Generation.Model;
using Training.Generation.Spawn_Place_Selector;
using Training.Lessons.Parameters;
using UnityEngine;
using Zenject;

namespace Systems.Spawn
{
    /// <summary>
    /// Фабрика спавна агентов конкретной среды. Позиция ищущего выбирается селектором клеток
    /// из Spawn-Place-Selector, а сам агент создаётся из префаба внутри контейнера среды.
    /// Выбор комнаты через IAgentSpawnRoomSelector пока не подключён: навигация использует одну комнату.
    /// </summary>
    public sealed class AgentSpawnFactory : IAgentSpawnFactory
    {
        private const int SeekerSpawnAmount = 1;

        private readonly SeekerView _seekerPrefab;
        private readonly Transform _environmentRoot;
        private readonly DiContainer _container;
        private readonly IAgentSpawnCellSelector _spawnCellSelector;
        private readonly GridMap _gridMap;
        private readonly RoomMap _roomMap;
        private readonly IAgentRegisty _agentRegistry;
        private SeekerView _seeker;

        public AgentSpawnFactory(
            SeekerView seekerPrefab,
            Transform environmentRoot,
            DiContainer container,
            IAgentSpawnCellSelector spawnCellSelector,
            GridMap gridMap,
            RoomMap roomMap,
            IAgentRegisty agentRegistry)
        {
            _seekerPrefab = seekerPrefab ?? throw new ArgumentNullException(nameof(seekerPrefab));
            _environmentRoot = environmentRoot ?? throw new ArgumentNullException(nameof(environmentRoot));
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _spawnCellSelector = spawnCellSelector
                ?? throw new ArgumentNullException(nameof(spawnCellSelector));
            _gridMap = gridMap ?? throw new ArgumentNullException(nameof(gridMap));
            _roomMap = roomMap ?? throw new ArgumentNullException(nameof(roomMap));
            _agentRegistry = agentRegistry ?? throw new ArgumentNullException(nameof(agentRegistry));
        }

        public AgentFacade SpawnSeeker(ScenarioConfiguration configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            Room spawnRoom = ResolveSpawnRoom();
            Vector2 spawnFloor = _spawnCellSelector
                .GetSpawnPositions(spawnRoom, _gridMap, SeekerSpawnAmount)
                .First();
            Vector3 spawnPosition = _gridMap.GetWorldFloorPosition(spawnFloor);
            spawnPosition.y = _gridMap.Origin.y + _seekerPrefab.transform.position.y;

            if (_seeker == null)
            {
                _seeker = _container.InstantiatePrefabForComponent<SeekerView>(
                    _seekerPrefab,
                    spawnPosition,
                    Quaternion.identity,
                    _environmentRoot);
            }
            else
            {
                _seeker.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);
            }

            if (_seeker.Rigidbody != null)
            {
                _seeker.Rigidbody.position = spawnPosition;
                _seeker.Rigidbody.rotation = Quaternion.identity;
                _seeker.Rigidbody.linearVelocity = Vector3.zero;
                _seeker.Rigidbody.angularVelocity = Vector3.zero;
            }

            _seeker.Facade.ResetForEpisode();
            _agentRegistry.RegisterSeeker(_seeker.Facade);
            _seeker.Facade.ApplyObservationProfile(configuration.ObservationProfile);
            _seeker.Facade.ApplyRewardProfile(configuration.RewardProfile);

            return _seeker.Facade;
        }

        private Room ResolveSpawnRoom()
        {
            if (_roomMap.Rooms == null || _roomMap.Rooms.Count == 0)
                throw new InvalidOperationException("Карта не содержит комнат для спавна агента.");

            return _roomMap.Rooms[0];
        }
    }
}
