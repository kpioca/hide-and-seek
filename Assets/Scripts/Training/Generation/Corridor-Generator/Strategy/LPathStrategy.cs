using System.Collections;
using System.Collections.Generic;
using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;
using Utilities;

namespace Training.Generation.Corridor_Generator.Strategy
{
    public sealed class LPathStrategy: ICorridorPathStrategy
    {
        private readonly IGridPathFactory _gridPathFactory;
        
        public LPathStrategy(IGridPathFactory gridPathFactory)
        {
            _gridPathFactory = gridPathFactory;
        }

        public bool TryGenerate(ConnectionRoom connection, GridRect gridRect, 
            IGridPathValidator validator, out GridPath path, int seed = 0)
        {
            path = default;
            
            var start = connection.FirstPoint.Position;
            var end = connection.SecondPoint.Position;

            foreach (var middle in GenerateMiddlePointCandidates(start, end))
            {
                var points = new[] { start, middle, end };

                GridPath candidate;
                try
                {
                    candidate = _gridPathFactory.BuildPathFromPoints(points,
                        connection.FirstPoint, connection.SecondPoint);
                }
                catch
                {
                    continue;
                }
                
                if(!validator.CanBuild(candidate))
                    continue;
                
                path = candidate;
                return true;
            }
            return false;
        }

        private IEnumerable<Vector2Int> GenerateMiddlePointCandidates(Vector2Int startPoint, Vector2Int endPoint)
        {
            //Обычные L пути
            yield return new Vector2Int(endPoint.x, startPoint.y);
            yield return new Vector2Int(startPoint.x, endPoint.y);
        }
    }
}