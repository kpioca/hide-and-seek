using Logging;
using Training.Lessons.Rewards;
using Training.Lessons.Rewards.DI;
using Utilities;
using Zenject;

namespace DI
{
    public class MainSceneInstaller: MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<Logger>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<Utilities.PrefabInstantiator>().AsSingle().NonLazy();
            RewardInstaller.Install(Container);
        }
    }
}
