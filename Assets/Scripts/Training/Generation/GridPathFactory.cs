using System;
using System.Collections.Generic;
using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation
{
    public class GridPathFactory: IGridPathFactory
    {
        public GridPath BuildPathFromPoints(IReadOnlyList<Vector2Int> points,
            ConnectionPoint startPoint, ConnectionPoint endPoint)
        {
            if(points == null)
                throw new ArgumentNullException(nameof(points));

            if (points.Count < 2)
                throw new ArgumentException("Для построения пути необходимо минимум две точки");
            
            var segments = new List<GridPathSegment>();

            for (int i = 0; i < points.Count - 1; i++)
            {
                var start = points[i];
                var end = points[i + 1];
                
                if(start == end)
                    continue;
                
                AddOrMergeSegment(segments, start, end);
            }

            return new GridPath(segments, startPoint, endPoint);
        }

        private void AddOrMergeSegment(List<GridPathSegment> segments,
            Vector2Int start, Vector2Int end)
        {
            var segment = new GridPathSegment(start, end);
            if (segments.Count == 0)
            {
                segments.Add(segment);
                return;
            }

            var previous = segments[^1];

            //Слияние сегментов
            if (previous.Direction == segment.Direction)
            {
                segments[^1] = new GridPathSegment(previous.Start, segment.End);
                return;
            }
            
            segments.Add(segment);
        }
    }
}