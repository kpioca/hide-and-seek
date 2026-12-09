using System;
using System.Collections.Generic;
using UnityEngine;

namespace Training.Generation.Model
{
    public readonly struct GridPathSegment
    {
        /// <summary>
        /// Начальная клетка пути
        /// </summary>
        public Vector2Int Start { get; }
        /// <summary>
        /// Конечная клетка пути
        /// </summary>
        public Vector2Int End { get; }
        public Vector2Int Direction { get; }
        /// <summary>
        /// Количество клеток пути
        /// </summary>
        public int Length => Mathf.Abs(End.x - Start.x) + Mathf.Abs(End.y - Start.y) + 1;
        public bool IsHorizontal => Start.y == End.y;
        public bool IsVertical => Start.x == End.x;
        
        public GridPathSegment(Vector2Int start, Vector2Int end)
        {
            Vector2Int delta = end - start;
            if (delta.x != 0 && delta.y != 0)
                throw new InvalidOperationException(
                    "Сегмент должен быть горизонтальным или вертикальным");
            if(delta.x == 0 && delta.y == 0)
                throw new InvalidOperationException(
                    "Сегмент должен иметь ненулевую длину");
            
            Start = start;
            End = end;
            Direction = CalculateDirection(end, start);
        }

        private static Vector2Int CalculateDirection(Vector2Int end, Vector2Int start)
        {
            Vector2Int delta = end - start;
            if (delta.x != 0)
                return new Vector2Int(
                    Math.Sign(delta.x),
                    0);
            if(delta.y != 0)
                return new Vector2Int(
                    0,
                    Math.Sign(delta.y));
            return Vector2Int.zero;
        }

        public IEnumerable<Vector2Int> GetSegmentCells()
        {
            for (int i = 0; i < Length; i++)
                yield return Start + i * Direction;
        }

        public override string ToString()
        {
            return $"Segment({Start} -> {End} | Direction - {Direction} | Length - {Length})";
        }
        
        
    }
}