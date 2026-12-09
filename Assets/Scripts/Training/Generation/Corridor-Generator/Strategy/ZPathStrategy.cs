using System;
using System.Collections;
using System.Collections.Generic;
using Training.Generation.Interface;
using Training.Generation.Model;
using Random = UnityEngine.Random;
using UnityEngine;

namespace Training.Generation.Corridor_Generator.Strategy
{
    public class ZPathStrategy: ICorridorPathStrategy
    {
        private readonly IGridPathFactory _gridPathFactory;
        private readonly int _maxAttempts;

        public ZPathStrategy(IGridPathFactory gridPathFactory, int maxAttempts)
        {
            _maxAttempts = maxAttempts;
            _gridPathFactory = gridPathFactory;
        }

        public bool TryGenerate(ConnectionRoom connection, GridRect gridRect,
            IGridPathValidator validator, out GridPath path, int seed = 0)
        {
            if (seed != 0)
                Random.InitState(seed);
            path = default;

            var start = connection.FirstPoint.Position;
            var end = connection.SecondPoint.Position;

            int attempts = 0;

            foreach (var points in GeneratePointCandidates(start, end))
            {
                if(attempts++ >= _maxAttempts)
                    break;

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns>Список точек пути, включая начало и конец</returns>
        private IEnumerable<IReadOnlyList<Vector2Int>> GeneratePointCandidates(Vector2Int start, Vector2Int end)
        {
            int minX = Mathf.Min(start.x, end.x);
            int maxX = Mathf.Max(start.x, end.x);
            
            int minY = Mathf.Min(start.y, end.y);
            int maxY = Mathf.Max(start.y, end.y);

            int middleX = (start.x + end.x) / 2;
            int middleY = (start.y + end.y) / 2;
            
            //Горизонтальный Z
            yield return GetHorizontalZ(start, end, middleX);
            
            //Вертикальный Z
            yield return GetVerticalZ(start, end, middleY);

            for (int i = 0; i < _maxAttempts - 2; i++)
            {
                int random = Random.Range(0, 2);
                if (random == 0)
                    yield return GetHorizontalZ(start, end, Random.Range(minX, maxX));
                else yield return GetVerticalZ(start, end, Random.Range(minY, maxY));
            }
        }
        
        IReadOnlyList<Vector2Int> GetHorizontalZ(Vector2Int start, Vector2Int end, int middleX)
        {
            return new[]
            {
                start,
                new Vector2Int(middleX, start.y),
                new Vector2Int(middleX, end.y),
                end
            };
        }

        IReadOnlyList<Vector2Int> GetVerticalZ(Vector2Int start, Vector2Int end, int middleY)
        {
            return new[]
            {
                start,
                new Vector2Int(start.x, middleY),
                new Vector2Int(end.x, middleY),
                end
            };
        }
    }
}