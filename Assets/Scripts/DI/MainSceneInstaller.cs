using Logging;
using Training.Lessons.Rewards;
using Training.Lessons.Rewards.DI;
using Zenject;

namespace DI
{
    public class MainSceneInstaller: MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<Logger>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<PrefabInstantiator>().AsSingle().NonLazy();
            RewardInstaller.Install(Container);
        }
    }
}