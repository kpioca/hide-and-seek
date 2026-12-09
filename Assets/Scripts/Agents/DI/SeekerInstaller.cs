using Agents.Actions;
using UnityEngine;
using Zenject;

namespace Agents.DI
{
    public class SeekerInstaller: MonoInstaller
    {
        [SerializeField] private AgentView _view;
        [SerializeField] private SeekerVisionSystem _visionSystem;
        
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<MovementController>().AsSingle();
            Container.BindInterfacesAndSelfTo<SeekerVisionSystem>().FromInstance(_visionSystem).AsSingle();
            Container.BindInterfacesAndSelfTo<AgentGrabSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<ActionHandler>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SeekerAgent>().FromInstance(_agent).AsSingle();
        }
    }
}