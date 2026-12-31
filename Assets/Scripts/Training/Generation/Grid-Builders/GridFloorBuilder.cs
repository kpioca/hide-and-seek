using System.Collections.Generic;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Grid_Builders
{
    public sealed class GridFloorBuilder: IGridFloorBuilder
    {
        private HashSet<GameObject> _floors = new();
        public void Build(GridMap gridMap, GameObject floorPrefab)
        {
            foreach (var floor in gridMap.GetScaledFloorCells())
                _floors.Add(
                    Object.Instantiate(
                        floorPrefab, gridMap.GetWorldFloorPosition(floor), Quaternion.identity
                        )
                    );
        }

        public void Clear()
        {
            foreach (var floor in _floors)
                Object.Destroy(floor);
            _floors.Clear();
        }
    }
}
