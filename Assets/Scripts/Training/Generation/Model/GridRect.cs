using System.Collections.Generic;
using UnityEngine;

namespace Training.Generation.Model
{
    public record GridRect
    {
        /// <summary>
        /// Координата X (в клетках)
        /// </summary>
        public readonly int X;
        /// <summary>
        /// Координата Y (в клетках)
        /// </summary>
        public readonly int Y;
        /// <summary>
        /// Ширина (в клетках)
        /// </summary>
        public readonly int Width;
        /// <summary>
        /// Высота (в клетках)
        /// </summary>
        public readonly int Height;
        
        /// <summary>
        /// Верхняя граница области (не включительно) (в клетках)
        /// </summary>
        public int MaxX => X + Width;
        
        /// <summary>
        /// Нижняя граница области (не включительно) (в клетках)
        /// </summary>
        public int MaxY => Y + Height;
        
        public GridRect(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public override string ToString()
        {
            return $"({X},{Y}) {Width}x{Height}";
        }

        public IEnumerable<Vector2Int> GetGridCells()
        {
            var cells = new List<Vector2Int>();
            for (int i = 0; i < Width; i++)
                for (int j = 0; j < Height; j++)
                    cells.Add(new Vector2Int(X+i, Y+j));
            return cells;
        }
        
        /// <summary>
        /// Минимальное расстояние между двумя прямоугольными областями сетки.
        /// Если области пересекаются или касаются — возвращает 0.
        /// </summary>
        /// <param name="other">Вторая область.</param>
        public float DistanceTo(GridRect other)
        {
            // Зазор по оси X: 0, если прямоугольники перекрываются по X
            int dx = Mathf.Max(0, Mathf.Max(this.X - other.MaxX, other.X - this.MaxX));
            // Зазор по оси Y: 0, если прямоугольники перекрываются по Y
            int dy = Mathf.Max(0, Mathf.Max(this.Y - other.MaxY, other.Y - this.MaxY));

            return Mathf.Sqrt(((float)dx * dx + (float)dy * dy));
        }
    }
}