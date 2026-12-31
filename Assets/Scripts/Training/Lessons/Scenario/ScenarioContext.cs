using System.Collections.Generic;
using System.Linq;
using Agents;
using Systems.Timer;
using Training.Environment.Interface;
using Training.Generation.Model;
using Training.Lessons.Actions;
using Training.Lessons.Parameters;
using Training.Lessons.Rewards;
using Training.Lessons.Scenario.Interface;
using Training.Lessons.Scenario.Observations.Data;
using Training.Lessons.Scenario.Observations.Enum;
using UnityEngine;
using Zenject;

namespace Training.Lessons.Scenario
{
    /// <summary>
    /// Набор данных, необходимый для вычисления условий завершения сценарий, а также вычисления результата завершения сценария
    /// </summary>
    public sealed class ScenarioContext: IReadOnlyScenarioContext
    {
        [Inject] private IAgentRegisty _agentRegistry;
        [Inject] private ITimerController _timerController;
        
        public float TimeStart { get; private set; }
        public IReadOnlyList<IAgentState> Agents =>
            _agentRegistry == null
                ? new List<IAgentState>()
                : _agentRegistry.AllAgents.Select(agent => agent.State).ToList();
        
        public ObservationProfile ObservationProfile { get; set; }
        public ActionProfile ActionProfile { get; set; }
        public RewardProfile RewardProfile { get; set; }
        public IScenario CurrentScenario { get; private set; }

        public bool HasActiveTarget => CurrentScenario != null && CurrentScenario.HasActiveTarget;
        public ScenarioTargetType ActiveTargetType =>
            CurrentScenario != null ? CurrentScenario.TargetType : ScenarioTargetType.None;
        public Vector3 ActiveTargetPosition =>
            CurrentScenario != null ? CurrentScenario.TargetPosition : Vector3.zero;
        public float RemainingTimeNormalized
        {
            get
            {
                if (_timerController == null || _timerController.Duration <= 0f)
                    return 0f;

                return Mathf.Clamp01(_timerController.RemainingTime / _timerController.Duration);
            }
        }
        
        public void SetCurrentTime()
        {
            TimeStart = Time.time;
        }

        public void BeginScenario(IScenario scenario)
        {
            if (scenario == null)
                throw new System.ArgumentNullException(nameof(scenario));

            CurrentScenario = scenario;
            ObservationProfile = scenario.Configuration.ObservationProfile;
            ActionProfile = scenario.Configuration.ActionProfile;
            RewardProfile = scenario.Configuration.RewardProfile;
            SetCurrentTime();
        }

        public void EndScenario()
        {
            CurrentScenario = null;
        }
    }
}
