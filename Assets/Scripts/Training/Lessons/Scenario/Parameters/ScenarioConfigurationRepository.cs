using System.Collections.Generic;
using System.Linq;
using GrayWolf.Gaze.Collections;
using Training.Lessons.Parameters.Interface;
using Training.Lessons.Scenario.Enum;
using UnityEngine;

namespace Training.Lessons.Parameters
{
    [CreateAssetMenu(fileName = "ScenarioConfigurationRepository", menuName = "HideAndSeek/New ScenarioConfigurationRepository")]
    public class ScenarioConfigurationRepository: ScriptableObject, IScenarioConfigurationRepository
    {
        [SerializedDictionary("Scenarios", "Configurations")]
        [SerializeField] private SerializedDictionary<ScenarioID, ScenarioConfiguration> Configurations;
    }
}