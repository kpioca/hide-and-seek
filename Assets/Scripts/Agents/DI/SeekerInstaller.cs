using Agents.Actions;
using Agents.Controller;
using Agents.Facade;
using Training.Lessons.Scenario.Observations;
using Training.Lessons.Scenario.Observations.Providers;
using UnityEngine;
using Zenject;

namespace Agents.DI
{
    public class SeekerInstaller: MonoInstaller
    {
        [SerializeField] private SeekerView _view;
        [SerializeField] private SeekerVisionSystem _visionSystem;
        
        public override void InstallBindings()
        {
            BindObservations();
            Container.BindInterfacesAndSelfTo<MovementController>().AsSingle();
            Container.BindInterfacesAndSelfTo<SeekerVisionSystem>().FromInstance(_visionSystem).AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<AgentGrabSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<ActionHandler>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<AgentModel>().AsSingle();
            Container.BindInterfacesAndSelfTo<SeekerController>().AsSingle();
            Container.BindInterfacesAndSelfTo<SeekerView>().FromInstance(_view).AsSingle();
            Container.BindInterfacesAndSelfTo<AgentFacade>().AsSingle().NonLazy();
        }
        
        private void BindObservations()
        {
            Container.BindInterfacesAndSelfTo<SelfObservationProvider>().AsSingle();
            Container.BindInterfacesAndSelfTo<ObservationCollector>().AsSingle();
        }
    }
}