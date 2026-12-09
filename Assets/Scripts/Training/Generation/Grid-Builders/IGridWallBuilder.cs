using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Grid_Builders
{
    public interface IGridWallBuilder
    {
        public void Build(GridMap gridMap, GameObject wallPrefab);
        public void Clear();
    }
}