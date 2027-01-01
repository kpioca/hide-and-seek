using System;
using Agents;
using Agents.Facade;
using Training.Lessons.Parameters;
using UnityEngine;
using Zenject;

namespace Systems.Spawn
{
    /// <summary>
    /// Создаёт или переставляет ищущего внутри DI-контейнера конкретной среды.
    /// </summary>
    public sealed class AgentSpawnFactory : IAgentSpawnFactory
    {
        private readonly SeekerView _seekerPrefab;
        private readonly Transform _environmentRoot;
        private readonly DiContainer _container;
        private readonly IAgentRegisty _agentRegistry;
        private SeekerView _seeker;

        public AgentSpawnFactory(
            SeekerView seekerPrefab,
            Transform environmentRoot,
            DiContainer container,
            IAgentRegisty agentRegistry)
        {
            _seekerPrefab = seekerPrefab ?? throw new ArgumentNullException(nameof(seekerPrefab));
            _environmentRoot = environmentRoot ?? throw new ArgumentNullException(nameof(environmentRoot));
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _agentRegistry = agentRegistry ?? throw new ArgumentNullException(nameof(agentRegistry));
        }

        public AgentFacade SpawnSeeker(ScenarioConfiguration configuration, Vector3 floorPosition, Quaternion rotation)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            Vector3 spawnPosition = floorPosition + Vector3.up * _seekerPrefab.transform.position.y;

            if (_seeker == null)
            {
                _seeker = _container.InstantiatePrefabForComponent<SeekerView>(
                    _seekerPrefab,
                    spawnPosition,
                    rotation,
                    _environmentRoot);
            }
            else
            {
                _seeker.transform.SetPositionAndRotation(spawnPosition, rotation);
            }

            if (_seeker.Rigidbody != null)
            {
                _seeker.Rigidbody.position = spawnPosition;
                _seeker.Rigidbody.rotation = rotation;
                _seeker.Rigidbody.linearVelocity = Vector3.zero;
                _seeker.Rigidbody.angularVelocity = Vector3.zero;
            }

            _seeker.Facade.ResetForEpisode();
            _agentRegistry.RegisterSeeker(_seeker.Facade);
            _seeker.Facade.ApplyObservationProfile(configuration.ObservationProfile);
            _seeker.Facade.ApplyRewardProfile(configuration.RewardProfile);

            return _seeker.Facade;
        }

    }
}
