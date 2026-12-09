using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Grid_Builders
{
    public interface IGridFloorBuilder
    {
        public void Build(GridMap gridMap, GameObject floorPrefab);
        public void Clear();
    }
}