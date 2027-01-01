using Training.Generation.Model;
using Training.Generation.Spawn_Place_Selector;
using Training.Lessons.Actions;
using Training.Lessons.Rewards;
using Training.Lessons.Scenario.Observations.Data;
using System;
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
        [field: SerializeField] public float TargetReachRadius { get; set; } = 0.75f;
        [field: SerializeField] public int OrientationBlock { get; set; }
        [field: SerializeField] public Vector2 TargetDistance { get; set; } = new(2f, 2f);

        public void Validate()
        {
            if (ObservationProfile == null || ObservationProfile.Observations == null)
                throw new InvalidOperationException($"[{name}] не задан ObservationProfile.");
            if (ActionProfile == null)
                throw new InvalidOperationException($"[{name}] не задан ActionProfile.");
            if (RewardProfile == null ||
                RewardProfile.Strategies == null ||
                RewardProfile.EventStrategies == null)
                throw new InvalidOperationException($"[{name}] не задан RewardProfile.");
            if (AgentParameters == null || AgentParameters.AmountSeekers < 1)
                throw new InvalidOperationException($"[{name}] не заданы параметры агента.");
            if (MapGenerationSettings == null)
                throw new InvalidOperationException($"[{name}] не заданы настройки карты.");
            if (DurationEpisode <= 0f)
                throw new InvalidOperationException($"[{name}] DurationEpisode должен быть больше нуля.");
            if (TargetReachRadius < 0f)
                throw new InvalidOperationException($"[{name}] TargetReachRadius не может быть отрицательным.");
        }
    }
}
