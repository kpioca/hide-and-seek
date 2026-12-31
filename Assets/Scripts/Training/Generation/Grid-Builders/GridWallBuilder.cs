using System.Collections.Generic;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Grid_Builders
{
    public class GridWallBuilder: IGridWallBuilder
    {
        private Dictionary<Vector2Int, (Vector2 offset, Vector3 rotation)> _wallDirections;
        private HashSet<GameObject> _walls = new();

        public void Build(GridMap gridMap, GameObject wallPrefab)
        {
            _wallDirections = new()
            {
                { Vector2Int.right, (new Vector2(0, gridMap.GridCellSpacing), new Vector3(0, -90, 0)) },
                { Vector2Int.left, (new Vector2(-gridMap.GridCellSpacing, 0), new Vector3(0, 90, 0)) },
                { Vector2Int.up, (new Vector2(-gridMap.GridCellSpacing, gridMap.GridCellSpacing), new Vector3(0, 180, 0)) },
                { Vector2Int.down, (new Vector2(0, 0), new Vector3(0, 0, 0)) }
            };
            
            foreach (var cellPos in gridMap.OccupiedCells)
            {
                TryCreateWall(cellPos, Vector2Int.right, wallPrefab, gridMap);
                TryCreateWall(cellPos, Vector2Int.left, wallPrefab, gridMap);
                TryCreateWall(cellPos, Vector2Int.up, wallPrefab, gridMap);
                TryCreateWall(cellPos, Vector2Int.down, wallPrefab, gridMap);
            }
        }
        
        public void Clear()
        {
            foreach (var wall in _walls)
                Object.Destroy(wall);
            _walls.Clear();
        }

        private bool TryCreateWall(Vector2Int cellPos, Vector2Int direction, 
            GameObject wallPrefab, GridMap gridMap)
        {
            if (!gridMap.IsOccupied(cellPos + direction))
            {
                Vector2 scaledCellPos = gridMap.GetScaledFloorCell(cellPos, gridMap.GridCellSpacing);
                Vector2 offset = _wallDirections[direction].offset;
                _walls.Add(
                    Object.Instantiate(
                        wallPrefab.gameObject,
                        gridMap.GetWorldFloorPosition(scaledCellPos) +
                        new Vector3(offset.x, 0, offset.y),
                        Quaternion.Euler(_wallDirections[direction].rotation))
                    );
                return true;
            }
            return false;
        }
    }
}
