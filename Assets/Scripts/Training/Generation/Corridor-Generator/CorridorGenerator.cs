using System.Collections.Generic;
using Logging;
using Training.Generation.Corridor_Generator.Strategy;
using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;
using Zenject;
using ILogger = Logging.Interfaces.ILogger;

namespace Training.Generation.Corridor_Generator
{
    public class CorridorGenerator: ICorridorGenerator
    {
        [Inject] private readonly ILogger _logger;
        private readonly IGridPathValidator _validator;
        private readonly ICorridorRasterizer _rasterizer;
        private readonly GridMap _gridMap;
        private readonly IEnumerable<ICorridorPathStrategy> _pathStrategies;
        
        public CorridorGenerator(IGridPathValidator validator,
            ICorridorRasterizer rasterizer,
            GridMap gridMap,
            IEnumerable<ICorridorPathStrategy> pathStrategies)
        {
            _validator = validator;
            _rasterizer = rasterizer;
            _gridMap = gridMap;
            _pathStrategies = pathStrategies;
        }

        public bool TryGenerate(ConnectionRoom connection, int corridorWidth,
            out GridPath path, int seed = 0)
        {
            path = default;
            foreach (var strategy in _pathStrategies)
            {
                if(!strategy.TryGenerate(connection, _gridMap.GridRect, _validator, out path, seed))
                    continue;
                _gridMap.TryOccupy(
                    _rasterizer.Rasterize(path, corridorWidth), true);
                return true;
            }
            return false;
        }
        
        public bool TryGenerate(IEnumerable<ConnectionRoom> connections, int corridorWidth, 
            out List<GridPath> paths, int seed = 0)
        {
            paths = new List<GridPath>();
            _logger.Log(this, "Generating corridors", LogTag.GENERATION);
            _logger.Log(this, "Path Strategies: ", _pathStrategies, LogTag.GENERATION);
            _logger.Log(this, "Connections: ", connections, LogTag.GENERATION);
            foreach (var connection in connections)
            {
                if (!TryPathStrategies(connection, corridorWidth, out var path, seed))
                    return false;
                paths.Add(path);
            }
            return true;
        }

        private bool TryPathStrategies(ConnectionRoom connection, int corridorWidth, out GridPath path,
            int seed = 0)
        {
            path = default;
            foreach (var strategy in _pathStrategies)
            {
                if (!strategy.TryGenerate(connection, _gridMap.GridRect, _validator, out path, seed))
                {
                    _logger.LogWarning(this, $"{connection} | {strategy} -> Fault Attempt!", LogTag.GENERATION);
                    continue;
                }
                _logger.Log(this, $"{connection} | {strategy} -> Success!\n{path}", LogTag.GENERATION);
                _logger.Log(this, "Path cells ", path.GetPathCells(), LogTag.GENERATION);
                _gridMap.TryOccupy(
                    _rasterizer.Rasterize(path, corridorWidth), true);
                return true;
            }
            return false;
        }
    }
}