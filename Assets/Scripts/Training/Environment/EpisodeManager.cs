using System;
using Agents;
using JetBrains.Annotations;
using Logging.Interfaces;
using Training.Environment.Interface;
using Training.Lessons.Scenario;
using Training.Lessons.Scenario.Enum;
using Training.Lessons.Scenario.Interface;
using Unity.MLAgents;
using Zenject;

namespace Training.Environment
{
    public sealed class EpisodeManager: IEpisodeManager
    {
        private EnvironmentParameters _parameters;
        
        [Inject] ILogger _logger;
        [Inject] private EnvironmentController _environmentController;
        [Inject] private IAgentRegisty _agentRegistry;
        [Inject] private IScenarioFactory _scenarioFactory;
        
        private ScenarioContext _scenarioContext;

        private bool _isFinished;
        public void BeginEpisode()
        {
            IScenario scenario = ChooseScenario(_parameters);
            if(scenario == null) return;
            
            _isFinished = false;
            _environmentController.BeginEpisode(scenario);
        }
        
        private IScenario ChooseScenario(EnvironmentParameters parameters)
        {
            ScenarioID? scenarioID = null;
            //TODO: добавить настоящий ключ
            try
            {
                scenarioID = (ScenarioID)parameters.GetWithDefault("template", 0);
            }
            catch (Exception e)
            {
                _logger.LogError(this, "ID из параметров среды не совпадает с существующими ID");
                return null;
            }
            
            IScenario scenario;
            try
            {
                scenario = _scenarioFactory.CreateScenario(scenarioID.Value, _scenarioContext);
            }
            catch (Exception e)
            {
                _logger.LogError(this, $"Сценария с ID '{scenarioID.Value}' не удалось найти в ScenarioFactory");
                return null;
            }
            
            return scenario;

        }

        public void HidersWon()
        {
            if(_isFinished)
                return;
            _isFinished = true;
            
            _agentRegistry.HiderGroup.SetGroupReward(1f);
            _agentRegistry.SeekerGroup.SetGroupReward(-1f);
            
            _environmentController.EndEpisode();
            
            _agentRegistry.HiderGroup.EndGroupEpisode();
            _agentRegistry.SeekerGroup.EndGroupEpisode();
        }
        
        public void SeekersWon()
        {
            if(_isFinished)
                return;
            _isFinished = true;
            
            _agentRegistry.HiderGroup.SetGroupReward(-1f);
            _agentRegistry.SeekerGroup.SetGroupReward(1f);
            
            _environmentController.EndEpisode();
            
            _agentRegistry.HiderGroup.EndGroupEpisode();
            _agentRegistry.SeekerGroup.EndGroupEpisode();
        }

        public void TimeExpired()
        {
            if(_isFinished)
                return;
            _isFinished = true;
            
            _environmentController.EndEpisode();
            
            _agentRegistry.HiderGroup.EndGroupEpisode();
            _agentRegistry.SeekerGroup.EndGroupEpisode();
        }
        
    }
}