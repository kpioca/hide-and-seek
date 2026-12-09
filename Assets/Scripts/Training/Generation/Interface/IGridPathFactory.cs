using System.Collections.Generic;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Interface
{
    public interface IGridPathFactory
    {
        GridPath BuildPathFromPoints(IReadOnlyList<Vector2Int> points,
            ConnectionPoint startPoint, ConnectionPoint endPoint);
    }
}