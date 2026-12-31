using Agents.Actions;
using Agents.Controller;
using Agents.Enum;
using Agents.Facade;
using Agents.Model;
using Agents.Scriptable_Objects;
using Training.Lessons.Rewards;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Rewards.Subscriptions;
using Training.Lessons.Scenario.Observations;
using Training.Lessons.Scenario.Observations.Interface;
using Training.Lessons.Scenario.Observations.Providers;
using Unity.MLAgents;
using UnityEngine;
using Zenject;

namespace Agents.DI
{
    public class SeekerInstaller: MonoInstaller
    {
        [SerializeField] private SeekerView _view;
        [SerializeField] private SeekerVisionSystem _visionSystem;
        [SerializeField] private AgentConfig _agentConfig;
        
        public override void InstallBindings()
        {
            if (_view == null)
                throw new System.InvalidOperationException("SeekerInstaller не получил SeekerView.");

            BindView();
            BindObservations();
            BindRewards();
            BindActions();
            BindModelAndController();

            if (_visionSystem != null)
                Container.BindInterfacesAndSelfTo<SeekerVisionSystem>()
                    .FromInstance(_visionSystem).AsSingle().NonLazy();
        }

        private void BindView()
        {
            Container.Bind<Agent>().FromInstance(_view).AsSingle();
            Container.Bind<AgentView>().FromInstance(_view).AsSingle();
            Container.BindInterfacesAndSelfTo<SeekerView>().FromInstance(_view).AsSingle();
        }
        
        private void BindObservations()
        {
            Container.BindInterfacesAndSelfTo<SelfObservationProvider>().AsSingle();
            Container.BindInterfacesAndSelfTo<TargetObservationProvider>().AsSingle();
            Container.BindInterfacesAndSelfTo<TeamObservationProvider>().AsSingle();
            Container.BindInterfacesAndSelfTo<TimeObservationProvider>().AsSingle();
            Container.BindInterfacesAndSelfTo<ObservationCollector>().AsSingle();
        }

        private void BindRewards()
        {
            Container.Bind<IRewardReceiver>()
                .FromInstance(new AgentRewardReceiver(_view)).AsSingle();
            Container.BindInterfacesAndSelfTo<RewardContext>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<RewardController>().AsSingle();
            Container.BindInterfacesAndSelfTo<SeekerRewardSubscriptionManager>().AsSingle().NonLazy();
        }

        private void BindActions()
        {
            Container.BindInterfacesAndSelfTo<MovementController>().AsSingle();
            Container.BindInterfacesAndSelfTo<AgentGrabSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<ActionHandler>().AsSingle().NonLazy();
        }

        private void BindModelAndController()
        {
            AgentConfig config = _agentConfig != null
                ? _agentConfig
                : ScriptableObject.CreateInstance<AgentConfig>();
            Container.BindInstance(config).AsSingle();
            Container.BindInstance(Team.Seeker).AsSingle();
            Container.BindInterfacesAndSelfTo<AgentModel>().AsSingle();
            Container.BindInterfacesAndSelfTo<SeekerController>().AsSingle();
            Container.BindInterfacesAndSelfTo<AgentFacade>().AsSingle().NonLazy();
        }
    }
}
