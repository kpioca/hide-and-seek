using Agents;
using Systems.Spawn;
using Systems.Timer;
using Training.Generation;
using Training.Generation.DI;
using Training.Generation.Spawn_Place_Selector;
using Training.Lessons.Parameters;
using Training.Lessons.Parameters.Interface;
using Training.Lessons.Rewards.DI;
using Training.Lessons.Rewards.Events;
using Training.Lessons.Scenario;
using Training.Lessons.Scenario.Interface;
using UnityEngine;
using Zenject;

namespace Training.Environment.DI
{
    public class EnvironmentInstaller: MonoInstaller
    {
        [SerializeField] private ScenarioConfigurationRepository _scenarioConfigurationRepository;
        [SerializeField] private MapGenerator _mapGenerator;
        [SerializeField] private SeekerView _seekerPrefab;

        public override void InstallBindings()
        {
            if (_scenarioConfigurationRepository == null)
                throw new System.InvalidOperationException(
                    "EnvironmentInstaller не получил ScenarioConfigurationRepository.");
            if (_mapGenerator == null)
                throw new System.InvalidOperationException(
                    "EnvironmentInstaller не получил MapGenerator.");
            if (_seekerPrefab == null)
                throw new System.InvalidOperationException(
                    "EnvironmentInstaller не получил префаб Seeker.");

            SignalBusInstaller.Install(Container);
            RewardInstaller.Install(Container);
            MapGenerationInstaller.Install(Container, _mapGenerator);

            Container.BindInterfacesAndSelfTo<AgentSpawnRoomSelector>().AsSingle();
            Container.BindInterfacesAndSelfTo<AgentSpawnCellSelector>().AsSingle();
            Container.BindInterfacesAndSelfTo<AgentSpawnFactory>()
                .AsSingle()
                .WithArguments(_seekerPrefab, gameObject.transform);
            
            Container.BindInterfacesAndSelfTo<EnvironmentController>()
                .FromComponentOn(gameObject)
                .AsSingle();
            Container.BindInterfacesAndSelfTo<AgentRegistry>().AsSingle();
            Container.BindInterfacesAndSelfTo<EpisodeManager>().AsSingle();

            Container.BindInterfacesAndSelfTo<TimerModel>().AsSingle();
            Container.BindInterfacesAndSelfTo<TimerController>().AsSingle();

            Container.BindInstance(_scenarioConfigurationRepository).AsSingle();
            Container.Bind<IScenarioConfigurationRepository>()
                .FromInstance(_scenarioConfigurationRepository).AsSingle();
            Container.BindInterfacesAndSelfTo<ScenarioContext>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScenarioRewardEventCaller>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScenarioFactory>().AsSingle();
        }
    }
}
