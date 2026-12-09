using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Training.Generation.Model
{
    public readonly struct GridPath
    {
        public IReadOnlyList<GridPathSegment> Segments { get; }
        public ConnectionPoint StartPoint { get; }
        public ConnectionPoint EndPoint { get; }
        
        public GridPath(IReadOnlyList<GridPathSegment> segments, 
            ConnectionPoint startPoint, ConnectionPoint endPoint)
        {
            if(segments == null)
                throw new ArgumentNullException(nameof(segments));
            Validate(segments);
            Segments = segments;
            StartPoint = startPoint;
            EndPoint = endPoint;
        }

        private static void Validate(IReadOnlyList<GridPathSegment> segments)
        {
            for (int i = 0; i < segments.Count; i++)
            {
                var segment = segments[i];
                
                if(segment.Start == segment.End)
                    throw new ArgumentException("Путь не может содержать сегменты, начало и конец которых совпадает");
                
                if(i == 0) continue;
                
                var previous = segments[i - 1];
                if (previous.End != segment.Start)
                    throw new ArgumentException("Сегменты пути должны быть соединены");
            }
        }

        public IEnumerable<Vector2Int> GetPathCells()
        {
            var list = new List<Vector2Int>();
            for (int i = 0; i < Segments.Count; i++)
                foreach (var cell in Segments[i].GetSegmentCells())
                    list.Add(cell);
            return list.Distinct().ToList();
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new();
            stringBuilder.Append($"Path: Segments = {Segments.Count}");
            foreach (var segment in Segments)
                stringBuilder.Append($"\n{segment}");
            return stringBuilder.ToString();
        }
    }
}