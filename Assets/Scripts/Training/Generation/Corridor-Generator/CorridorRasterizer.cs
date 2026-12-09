using System;
using System.Collections.Generic;
using Training.Generation.Model;
using Unity.VisualScripting;
using UnityEngine;

namespace Training.Generation.Corridor_Generator
{
    public class CorridorRasterizer: ICorridorRasterizer
    {
        public HashSet<Vector2Int> Rasterize(GridPath path, int width)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            
            if(width % 2 == 0)
                throw new ArgumentException("Ширина коридора должна быть нечетной", nameof(width));
            
            var cells = new HashSet<Vector2Int>();

            foreach (var segment in path.Segments)
                RasterizeSegment(segment, width, cells);

            return cells;
        }

        private void RasterizeSegment(GridPathSegment segment, int width, 
            HashSet<Vector2Int> cells)
        {
            int halfWidth = width / 2;
            Vector2Int direction = segment.Direction;
            Vector2Int current = segment.Start;

            foreach (var segmentCell in segment.GetSegmentCells())
            {
                AddWidth(segmentCell, direction, halfWidth, cells);
            }
        }

        private void AddWidth(Vector2Int center, Vector2Int direction, 
            int halfWidth, HashSet<Vector2Int> cells)
        {
            if(direction.x != 0)
            {
                for(int y = -halfWidth; y <= halfWidth; y++)
                    cells.Add(center + new Vector2Int(0, y));
                return;
            }
            
            if(direction.y != 0)
            {
                for(int x = -halfWidth; x <= halfWidth; x++)
                    cells.Add(center + new Vector2Int(x, 0));
                return;
            }

            throw new InvalidOperationException("Направление сегмента не может быть нулевым");
        }
    }
}