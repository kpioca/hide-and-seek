using Agents;
using Systems.Spawn;
using Systems.Timer;
using Training.Generation.Spawn_Place_Selector;
using Training.Lessons.Parameters;
using Training.Lessons.Parameters.Interface;
using Training.Lessons.Rewards.Events;
using Training.Lessons.Scenario;
using Training.Lessons.Scenario.Interface;
using Zenject;

namespace Training.Environment.DI
{
    public class EnvironmentInstaller: MonoInstaller
    {
        [UnityEngine.SerializeField] private ScenarioConfigurationRepository _scenarioConfigurationRepository;

        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);
            Container.BindInterfacesAndSelfTo<AgentSpawnRoomSelector>().AsSingle();
            Container.BindInterfacesAndSelfTo<AgentSpawnCellSelector>().AsSingle();
            Container.BindInterfacesAndSelfTo<AgentSpawnFactory>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<EnvironmentController>().FromComponentsInHierarchy().AsSingle();
            Container.BindInterfacesAndSelfTo<AgentRegistry>().AsSingle();
            Container.BindInterfacesAndSelfTo<EpisodeManager>().AsSingle();

            Container.BindInterfacesAndSelfTo<TimerModel>().AsSingle();
            Container.BindInterfacesAndSelfTo<TimerController>().AsSingle();

            if (_scenarioConfigurationRepository == null)
                throw new System.InvalidOperationException(
                    "EnvironmentInstaller не получил ScenarioConfigurationRepository.");

            Container.BindInstance(_scenarioConfigurationRepository).AsSingle();
            Container.Bind<IScenarioConfigurationRepository>()
                .FromInstance(_scenarioConfigurationRepository).AsSingle();
            Container.BindInterfacesAndSelfTo<ScenarioContext>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScenarioRewardEventCaller>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScenarioFactory>().AsSingle();
        }
    }
}
