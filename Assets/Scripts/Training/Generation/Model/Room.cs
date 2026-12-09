using System;
using System.Collections.Generic;
using UnityEngine;

namespace Training.Generation.Model
{
    public record Room
    {
        public readonly GridRect Bounds;
        /// <summary>
        /// Координата X (в клетках)
        /// </summary>
        public int X => Bounds.X;
        /// <summary>
        /// Координата Y (в клетках)
        /// </summary>
        public int Y => Bounds.Y;
        /// <summary>
        /// Ширина (в клетках)
        /// </summary>
        public int Width => Bounds.Width;
        /// <summary>
        /// Высота (в клетках)
        /// </summary>
        public int Height => Bounds.Height;
        /// <summary>
        /// Верхняя граница области (не входит в область) (в клетках)
        /// </summary>
        public int MaxX => Bounds.MaxX;
        /// <summary>
        /// Нижняя граница области (входит в область) (в клетках)
        /// </summary>
        public int MaxY => Bounds.MaxY;
        
        /// <summary>
        /// Центральная клетка комнаты
        /// </summary>

        public Vector2Int Center => new(
            Bounds.X + Bounds.Width / 2,
            Bounds.Y + Bounds.Height / 2
            );
        
        public Room(GridRect bounds)
        {
            Bounds = bounds;
        }

        public override string ToString()
        {
            return $"Room: {Bounds}";
        }
    }
}