using System.Collections.Generic;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Corridor_Generator
{
    public interface ICorridorRasterizer
    {
        HashSet<Vector2Int> Rasterize(GridPath path, int width);
    }
}