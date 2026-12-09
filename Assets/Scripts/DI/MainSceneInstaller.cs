using Logging;
using Zenject;

namespace DI
{
    public class MainSceneInstaller: MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<Logger>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<PrefabInstantiator>().AsSingle().NonLazy();
        }
    }
}