using System.Collections.Generic;
using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Corridor_Generator.Strategy.AStar
{
    public interface IAStar
    {
        IReadOnlyList<Vector2Int> Find(Vector2Int start, Vector2Int end,
            GridRect gridRect, IGridPathValidator validator, AStarSettings settings);
    }
}