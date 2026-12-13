using Training.Generation.Model;
using Training.Generation.Spawn_Place_Selector;
using Training.Lessons.Actions;
using Training.Lessons.Rewards;
using Training.Lessons.Scenario.Observations.Data;
using UnityEngine;

namespace Training.Lessons.Parameters
{
    [CreateAssetMenu(fileName = "ScenarioConfiguration", menuName = "Scenario Configuration")]
    public class ScenarioConfiguration: ScriptableObject
    {
        [field: SerializeField] public ObservationProfile ObservationProfile { get; private set; }
        [field: SerializeField] public ActionProfile ActionProfile { get; private set; }
        [field: SerializeField] public RewardProfile RewardProfile { get; private set; }
        
        [field: SerializeField] public AgentParameters AgentParameters { get; set; }
        [field: SerializeField] public MapGenerationSettings MapGenerationSettings { get; set; }
        [field: SerializeField] public SpawnRoomSettings SpawnRoomSettings { get; set; }
        [field: SerializeField] public float DurationEpisode { get; set; }
    }
}