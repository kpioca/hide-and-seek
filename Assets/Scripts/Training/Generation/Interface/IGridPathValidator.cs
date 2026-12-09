using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Interface
{
    public interface IGridPathValidator
    {
        bool CanEnter(Vector2Int cell);
        bool CanBuild(GridPath path);
    }
}