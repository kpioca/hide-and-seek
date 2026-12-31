using UnityEngine;
using Zenject;

namespace Training.Generation.DI
{
    public class TestGenerationSceneInstaller: MonoInstaller
    {
        [SerializeField] private MapGenerator _mapGenerator;
        public override void InstallBindings()
        {
            MapGenerationInstaller.Install(Container, _mapGenerator);
        }
    }
}
