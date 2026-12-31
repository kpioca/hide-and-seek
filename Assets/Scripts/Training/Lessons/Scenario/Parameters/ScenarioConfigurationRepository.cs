using System.Collections.Generic;
using GrayWolf.Gaze.Collections;
using System;
using Training.Lessons.Parameters.Interface;
using Training.Lessons.Scenario.Enum;
using UnityEngine;

namespace Training.Lessons.Parameters
{
    [CreateAssetMenu(fileName = "ScenarioConfigurationRepository", menuName = "HideAndSeek/New ScenarioConfigurationRepository")]
    public class ScenarioConfigurationRepository: ScriptableObject, IScenarioConfigurationRepository
    {
        [SerializedDictionary("Scenarios", "Configurations")]
        [SerializeField] private SerializedDictionary<ScenarioID, ScenarioConfiguration> Configurations = new();

        public ScenarioConfiguration Get(ScenarioID scenarioID)
        {
            if (TryGet(scenarioID, out var configuration))
                return configuration;

            throw new KeyNotFoundException(
                $"В репозитории нет конфигурации для сценария [{scenarioID}].");
        }

        public bool TryGet(ScenarioID scenarioID, out ScenarioConfiguration configuration)
        {
            if (Configurations != null)
                return Configurations.TryGetValue(scenarioID, out configuration);

            configuration = null;
            return false;
        }
    }
}
