using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Training.Generation.Binary_Space_Partitioning.Interface;
using Training.Generation.Connection_Generator;
using Training.Generation.Corridor_Generator;
using Training.Generation.Grid_Builders;
using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;
using Zenject;

namespace Training.Generation
{
    public class MapGenerator: MonoBehaviour, IMapGenerator
    {
        [Header("Settings for generation by button")]
        [SerializeField] private int _padding = 1;
        [SerializeField] private int _width = 60;
        [SerializeField] private int _height = 60;
        [SerializeField] private int _minPartitionSize = 8;
        [SerializeField] private int _maxDepth = 4;
        [SerializeField] private int _corridorWidth = 1;
        [SerializeField] private bool _squareRooms = true;
        
        [Header("Generator Settings")]
        [SerializeField] private int _generationAttempts = 20;
        [Header("References")]
        [SerializeField] private GameObject _floorPrefab;
        [SerializeField] private GameObject _wallPrefab;
        
        [Inject] private IBSPGenerator _bspGenerator;
        [Inject] private IBSPRoomGenerator _bspRoomGenerator;
        [Inject] private IBSPConnectionGenerator _bspConnectionGenerator;
        [Inject] private IExtraConnectionGenerator _extraConnectionGenerator;
        [Inject] private GridMap _gridMap;
        [Inject] private RoomMap _roomMap;
        [Inject] private ICorridorGenerator _corridorGenerator;
        
        [Inject] private IGridFloorBuilder _gridFloorBuilder;
        [Inject] private IGridWallBuilder _gridWallBuilder;

        public void GenerateRoom(int width, int height)
        {
            Clear();
            var bounds = new GridRect(0, 0, width, height);
            _gridMap.Initialize(bounds);
            _gridMap.SetOrigin(transform.position);
            _gridMap.Occupy(bounds.GetGridCells());
            
            _gridFloorBuilder.Build(_gridMap, _floorPrefab);
            _gridWallBuilder.Build(_gridMap, _wallPrefab);
        }
        public void GenerateMap(MapGenerationSettings settings)
        {
            _gridMap.SetOrigin(transform.position);
            for (int i = 0; i < _generationAttempts; i++)
            {
                Clear();
                
                if (settings.GenerateOneRoom)
                {
                    GenerateOneRoom(settings);
                    break;
                }
                
                _bspGenerator.Initialize(settings.MinPartitionSize, settings.MaxDepth);
                var root = _bspGenerator.Generate(settings.Width, settings.Height, settings.Seed);
                
                _bspRoomGenerator.Initialize(settings.RoomPadding, settings.MinPartitionSize - settings.RoomPadding * 2 - 2, settings.SquareRooms);
                var rooms = _bspRoomGenerator.GenerateRooms(root, settings.Seed);
                _gridMap.Initialize(root.Bounds);
                _gridMap.Occupy(rooms.SelectMany(room => room.Bounds.GetGridCells()));
                
                var connections = _bspConnectionGenerator.Generate(root);
                if (settings.GenerateExtraConnections)
                    connections.AddRange(_extraConnectionGenerator.Generate(rooms, connections, settings.ExtraConnectionSettings));
                if(!_corridorGenerator.TryGenerate(connections, settings.CorridorWidth, out var paths, settings.Seed))
                  continue;
                
                _roomMap.Initialize(rooms, connections, paths);
                _gridFloorBuilder.Build(_gridMap, _floorPrefab);
                _gridWallBuilder.Build(_gridMap, _wallPrefab);
                break;
            }
        }

        private void GenerateOneRoom(MapGenerationSettings settings)
        {
            Clear();
            var bounds = new GridRect(0, 0, settings.Width, settings.Height);
            _gridMap.Initialize(bounds);
            _gridMap.SetOrigin(transform.position);
            _gridMap.Occupy(bounds.GetGridCells());
            _roomMap.Initialize(
                new List<Room> { new Room(bounds) },
                new List<ConnectionRoom>(),
                new List<GridPath>());
            _gridFloorBuilder.Build(_gridMap, _floorPrefab);
            _gridWallBuilder.Build(_gridMap, _wallPrefab);
        }
        [ContextMenu("Generate Room")]
        public void GenerateRoom()
        {
            GenerateRoom(_width, _height);
        }
        
        [ContextMenu("Generate Map")]
        public void GenerateMap()
        {
            var settings = new MapGenerationSettings()
            {
                Width = _width,
                Height = _height,
                MinPartitionSize = _minPartitionSize,
                RoomPadding = _padding,
                MaxDepth = _maxDepth,
                CorridorWidth = _corridorWidth,
                SquareRooms = _squareRooms,
                GenerateExtraConnections = true,
                ExtraConnectionSettings = new ExtraConnectionSettings()
            };
            GenerateMap(settings);
        }

        public void Clear()
        {
            _gridMap.Clear();
            _gridFloorBuilder.Clear();
            _gridWallBuilder.Clear();
        }
    }
}
