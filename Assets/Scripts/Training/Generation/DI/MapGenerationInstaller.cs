using System;
using Training.Generation.Binary_Space_Partitioning;
using Training.Generation.Binary_Space_Partitioning.Interface;
using Training.Generation.Connection_Generator;
using Training.Generation.Corridor_Generator;
using Training.Generation.Corridor_Generator.Strategy;
using Training.Generation.Corridor_Generator.Strategy.AStar;
using Training.Generation.Grid_Builders;
using Training.Generation.Model;
using Zenject;

namespace Training.Generation.DI
{
    /// <summary>
    /// Привязки генерации карты. Выполняются в контейнере конкретной среды,
    /// чтобы GridMap, RoomMap и строители не были общими для нескольких сред.
    /// </summary>
    public static class MapGenerationInstaller
    {
        public static void Install(DiContainer container, MapGenerator mapGenerator)
        {
            if (container == null)
                throw new ArgumentNullException(nameof(container));
            if (mapGenerator == null)
                throw new ArgumentNullException(nameof(mapGenerator));

            container.BindInterfacesAndSelfTo<BSPGenerator>().AsSingle();
            container.BindInterfacesAndSelfTo<BSPRoomGenerator>().AsSingle();
            container.BindInterfacesAndSelfTo<ConnectionPointSelector>().AsSingle();
            container.BindInterfacesAndSelfTo<BSPConnectionGenerator>().AsSingle();
            container.BindInterfacesAndSelfTo<ExtraConnectionGenerator>().AsSingle();
            container.BindInterfacesAndSelfTo<GridMap>().AsSingle().WithArguments(2.5f);
            container.BindInterfacesAndSelfTo<RoomMap>().AsSingle();
            container.BindInterfacesAndSelfTo<GridPathValidator>().AsSingle();
            container.BindInterfacesAndSelfTo<CorridorRasterizer>().AsSingle();
            container.BindInterfacesAndSelfTo<CorridorGenerator>().AsSingle();
            container.BindInterfacesAndSelfTo<GridFloorBuilder>().AsSingle();
            container.BindInterfacesAndSelfTo<GridWallBuilder>().AsSingle();
            container.BindInterfacesAndSelfTo<GridPathFactory>().AsSingle();

            BindPathStrategies(container);
            container.BindInterfacesAndSelfTo<MapGenerator>()
                .FromComponentOn(mapGenerator.gameObject)
                .AsSingle();
        }

        private static void BindPathStrategies(DiContainer container)
        {
            container.Bind<ICorridorPathStrategy>().To<LPathStrategy>().AsCached().NonLazy();
            container.Bind<ICorridorPathStrategy>().To<ZPathStrategy>().AsCached().WithArguments(8).NonLazy();
            container.BindInterfacesAndSelfTo<AStarPath>().AsSingle();
            container.Bind<ICorridorPathStrategy>().To<AStarPathStrategy>().AsCached().NonLazy();
        }
    }
}
