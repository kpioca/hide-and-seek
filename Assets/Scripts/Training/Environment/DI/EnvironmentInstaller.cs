using Agents;
using Training.Generation.Spawn_Place_Selector;
using Training.Lessons.Scenario.Observations.Data;
using Zenject;

namespace Training.Environment.DI
{
    public class EnvironmentInstaller: MonoInstaller
    {
        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);
            Container.BindInterfacesAndSelfTo<AgentSpawnRoomSelector>().AsSingle();
            Container.BindInterfacesAndSelfTo<AgentSpawnCellSelector>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<EnvironmentController>().FromComponentsInHierarchy().AsSingle();
            Container.BindInterfacesAndSelfTo<AgentRegistry>().AsSingle();
            Container.BindInterfacesAndSelfTo<EpisodeManager>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<ObservationProfile>().AsSingle();
            
        }
    }
}