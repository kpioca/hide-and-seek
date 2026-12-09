using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Corridor_Generator.Strategy.AStar
{
    public class AStarPathStrategy: ICorridorPathStrategy
    {
        private readonly IAStar _aStar;
        private readonly IGridPathFactory _gridPathFactory;
        private readonly int _maxAttempts = 10;

        public AStarPathStrategy(IAStar aStar, IGridPathFactory gridPathFactory)
        {
            _aStar = aStar;
            _gridPathFactory = gridPathFactory;
        }

        public bool TryGenerate(ConnectionRoom connection, GridRect gridRect, IGridPathValidator validator, out GridPath path, int seed = 0)
        {
            path = default;

            var start = connection.FirstPoint.Position;
            var end = connection.SecondPoint.Position;

            var configurations = new[]
            {
                new AStarSettings(
                    1,
                    turnPenalty: 0),

                new AStarSettings(
                    3,
                    turnPenalty: 2),

                new AStarSettings(
                    5,
                    turnPenalty: 5)
            };

            for (int i = 0;
                 i < Mathf.Min(_maxAttempts, configurations.Length);
                 i++)
            {
                var points = _aStar.Find(
                    start,
                    end,
                    gridRect,
                    validator,
                    configurations[i]);

                if (points == null)
                    continue;

                var candidate = _gridPathFactory.BuildPathFromPoints(
                    points,
                    connection.FirstPoint,
                    connection.SecondPoint);

                if (!validator.CanBuild(candidate))
                    continue;

                path = candidate;
                return true;
            }

            return false;
        }
    }
}