using Training.Generation.Binary_Space_Partitioning;
using Training.Generation.Binary_Space_Partitioning.Interface;
using Training.Generation.Connection_Generator;
using Training.Generation.Corridor_Generator;
using Training.Generation.Corridor_Generator.Strategy;
using Training.Generation.Corridor_Generator.Strategy.AStar;
using Training.Generation.Grid_Builders;
using Training.Generation.Model;
using UnityEngine;
using Zenject;

namespace Training.Generation.DI
{
    public class TestGenerationSceneInstaller: MonoInstaller
    {
        [SerializeField] private MapGenerator _mapGenerator;
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<BSPGenerator>().AsSingle();
            Container.BindInterfacesAndSelfTo<BSPRoomGenerator>().AsSingle();
            Container.BindInterfacesAndSelfTo<ConnectionPointSelector>().AsSingle();
            Container.BindInterfacesAndSelfTo<BSPConnectionGenerator>().AsSingle();
            Container.BindInterfacesAndSelfTo<ExtraConnectionGenerator>().AsSingle();
            Container.BindInterfacesAndSelfTo<GridMap>().AsSingle().WithArguments(2.5f);
            Container.BindInterfacesAndSelfTo<RoomMap>().AsSingle();
            Container.BindInterfacesAndSelfTo<GridPathValidator>().AsSingle();
            Container.BindInterfacesAndSelfTo<CorridorRasterizer>().AsSingle();
            Container.BindInterfacesAndSelfTo<CorridorGenerator>().AsSingle();
            Container.BindInterfacesAndSelfTo<GridFloorBuilder>().AsSingle();
            Container.BindInterfacesAndSelfTo<GridWallBuilder>().AsSingle();
            Container.BindInterfacesAndSelfTo<GridPathFactory>().AsSingle();
            
            BindPathStrategies();
            Container.BindInterfacesAndSelfTo<MapGenerator>().FromComponentOn(_mapGenerator.gameObject).AsSingle();
        }

        private void BindPathStrategies()
        {
            Container.Bind<ICorridorPathStrategy>().To<LPathStrategy>().AsCached().NonLazy();
            Container.Bind<ICorridorPathStrategy>().To<ZPathStrategy>().AsCached().WithArguments(8).NonLazy();
            Container.BindInterfacesAndSelfTo<AStarPath>().AsSingle();
            Container.Bind<ICorridorPathStrategy>().To<AStarPathStrategy>().AsCached().NonLazy();
        }
    }
}
