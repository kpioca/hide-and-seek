using System;
using Systems.Timer;
using Training.Environment.Interface;
using Training.Generation;
using Training.Generation.Interface;
using Training.Generation.Model;
using Training.Lessons.Scenario;
using Training.Lessons.Scenario.Interface;
using Unity.MLAgents;
using UnityEngine;
using Zenject;

namespace Training.Environment
{
    public class EnvironmentController: MonoBehaviour, IEnvironmentController
    {
        [Inject] private IMapGenerator _mapGenerator;
        [Inject] private ITimerController _timerController;
        
        private bool _isEpisodeRunning;

        public void BeginEpisode(IScenario scenario)
        {
            if(_isEpisodeRunning)
                return;
            
            GenerateMap(scenario.Configuration.MapGenerationSettings);
            ResetAgents();
            ResetTimer(scenario.Configuration.DurationScenario);
        }

        public void EndEpisode()
        {
            throw new System.NotImplementedException();
        }

        private void GenerateMap(MapGenerationSettings mapGenerationSettings)
        {
            _mapGenerator.GenerateMap(mapGenerationSettings);
        }

        private void ResetAgents()
        {
            
        }

        private void ResetTimer(float duration)
        {
            _timerController.StartTimer(duration);
        }
    }
}