using Training.Generation.Corridor_Generator;
using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation
{
    public class GridPathValidator: IGridPathValidator
    {
        private readonly GridMap _gridMap;
        
        public GridPathValidator(GridMap gridMap)
        {
            _gridMap = gridMap;
        }
        
        public bool CanEnter(Vector2Int cell)
        {
            return !_gridMap.IsOccupied(cell);
        }

        public bool CanBuild(GridPath path)
        {
            foreach (var segment in path.Segments)
            {
                foreach (var cell in segment.GetSegmentCells())
                {
                    if (!_gridMap.IsOccupied(cell))
                        continue;
                
                    return false;   
                }
            }
            return true;
        }
    }
}