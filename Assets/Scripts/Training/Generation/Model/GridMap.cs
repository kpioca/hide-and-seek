using System;
using System.Collections.Generic;
using Training.Generation.Interface;
using UnityEngine;

namespace Training.Generation.Model
{
    public class GridMap
    {
        public GridRect GridRect { get; private set; }
        public float GridCellSpacing { get; private set; }
        public Vector3 Origin { get; private set; }
        private readonly HashSet<Vector2Int> _occupied = new();
        public IReadOnlyCollection<Vector2Int> OccupiedCells => _occupied;

        public GridMap(float gridCellSpacing)
        {
            if(gridCellSpacing <= 0)
                throw new ArgumentOutOfRangeException(nameof(gridCellSpacing), 
                    "Расстояние между клетками должно быть больше нуля");
            GridCellSpacing = gridCellSpacing;
        }
        public void Initialize(GridRect gridRect)
        {
            Clear();
            GridRect = gridRect;
        }
        public void SetOrigin(Vector3 origin)
        {
            Origin = origin;
        }
        public Vector3 GetWorldFloorPosition(Vector2Int cell)
        {
            return GetWorldFloorPosition(GetScaledFloorCell(cell));
        }
        public Vector3 GetWorldFloorPosition(Vector2 scaledFloor)
        {
            return new Vector3(Origin.x + scaledFloor.x, Origin.y, Origin.z + scaledFloor.y);
        }
        public bool IsOccupied(Vector2Int position) => _occupied.Contains(position);
        
        public void Clear()
        {
            _occupied.Clear();
        }
        public void Occupy(Vector2Int position)
        {
            if(IsOccupied(position))
                throw new InvalidOperationException($"Позиция [{position}] на сетке уже занята");
            _occupied.Add(position);
        }

        public void Occupy(IEnumerable<Vector2Int> positions)
        {
            foreach (var pos in positions)
                Occupy(pos);
        }

        public bool TryOccupy(Vector2Int position)
        {
            if(IsOccupied(position))
                return false;
            _occupied.Add(position);
            return true;
        }

        public bool TryOccupy(IEnumerable<Vector2Int> positions, bool skipFaults = false)
        {
            bool result = true;
            foreach (var pos in positions)
            {
                if (!TryOccupy(pos))
                    result = false;
                if (result == false && !skipFaults)
                    return false;
            }
            return result;
        }
        
        
        public Vector2 GetScaledFloorCell(Vector2Int cell, float cellSpacing)
        {
            if(cellSpacing <= 0)
                throw new ArgumentOutOfRangeException(nameof(cellSpacing), 
                    "Расстояние между клетками должно быть больше нуля");
            return (Vector2)cell * cellSpacing;
        }
        
        public Vector2 GetScaledFloorCell(Vector2Int cell)
        {
            return (Vector2)cell * GridCellSpacing;
        }
        
        public IEnumerable<Vector2> GetScaledFloorCells(float cellSpacing)
        {
            if(cellSpacing <= 0)
                throw new ArgumentOutOfRangeException(nameof(cellSpacing), 
                    "Расстояние между клетками должно быть больше нуля");
            
            foreach (var cell in _occupied)
                yield return (Vector2)cell * cellSpacing;
        }
        
        public IEnumerable<Vector2> GetScaledFloorCells()
        {
            foreach (var cell in _occupied)
                yield return (Vector2)cell * GridCellSpacing;
        }
    }
}
