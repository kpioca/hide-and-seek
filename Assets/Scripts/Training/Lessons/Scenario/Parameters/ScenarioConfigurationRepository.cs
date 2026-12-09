using System.Collections.Generic;
using System.Linq;
using Training.Lessons.Parameters.Interface;
using Training.Lessons.Scenario.Enum;
using UnityEngine;

namespace Training.Lessons.Parameters
{
    [CreateAssetMenu(fileName = "ScenarioConfigurationRepository", menuName = "HideAndSeek/New ScenarioConfigurationRepository")]
    public class ScenarioConfigurationRepository: ScriptableObject, IScenarioConfigurationRepository
    {
        [SerializeField] private ConfigurationWithID[] _configurations;

        public Dictionary<ScenarioID, ScenarioConfiguration> Configurations => 
            _configurations.ToDictionary(config => config.ScenarioID, config => config.ScenarioConfiguration);

        private class ConfigurationWithID
        {
            public ScenarioID ScenarioID { get; set; }
            public ScenarioConfiguration ScenarioConfiguration { get; set; }
        }
    }
}