using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Connection_Generator
{
    public class ConnectionPointSelector: IConnectionPointSelector
    {
        public (Vector2Int First, Vector2Int Second) FindClosestExternalPoints(Room first,
            Room second)
        {
            int firstX = GetClosestPointOnAxis(first.X, first.MaxX, second.X, second.MaxX);
            int secondX = GetClosestPointOnAxis(second.X, second.MaxX, first.X, first.MaxX);
            int firstY = GetClosestPointOnAxis(first.Y, first.MaxY, second.Y, second.MaxY);
            int secondY = GetClosestPointOnAxis(second.Y, second.MaxY, first.Y, first.MaxY);
            
            var firstPoint = new Vector2Int(firstX, firstY);
            var secondPoint = new Vector2Int(secondX, secondY);
            
            return (OffsetPointToOutside(first, firstPoint),  OffsetPointToOutside(second, secondPoint));
        }

        /// <summary>
        /// Вычисляет ближайшую точку одной области по отношению к другой области (по одной оси)
        /// </summary>
        /// <returns></returns>
        private int GetClosestPointOnAxis(int firstMin, int firstMax, int secondMin, int secondMax)
        {
            // Есть пересечение
            if (firstMin < secondMax && secondMin < firstMax)
            {
                int overlapMin = Mathf.Max(firstMin, secondMin);
                int overlapMax = Mathf.Min(firstMax, secondMax);

                return (overlapMin + overlapMax - 1) / 2;
            }

            // First находится левее Second
            if (firstMax <= secondMin)
                return firstMax - 1;

            // First находится правее Second.
            return firstMin;
        }

        /// <summary>
        /// Смещает точку на 1 во внешнюю сторону комнаты
        /// </summary>
        /// <returns></returns>
        private Vector2Int OffsetPointToOutside(Room room, Vector2Int point)
        {
            if (point.x == room.MaxX-1)
                return point + new Vector2Int(1, 0);
            if (point.x == room.X)
                return point + new Vector2Int(-1, 0);
            if (point.y == room.MaxY-1)
                return point + new Vector2Int(0, 1);
            if (point.y == room.Y)
                return point + new Vector2Int(0, -1);
            return point;
        }
    }
}