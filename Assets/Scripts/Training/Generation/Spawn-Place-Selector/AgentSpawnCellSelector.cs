using System;
using System.Collections.Generic;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Spawn_Place_Selector
{
    public class AgentSpawnCellSelector: IAgentSpawnCellSelector
    {
        public IEnumerable<Vector3> GetSpawnPositions(Room room, GridMap gridMap, int amount)
        {
            var cells = GetAvailableCells(room);
            if (cells.Count < amount)
                throw new ArgumentOutOfRangeException(nameof(amount), "Доступных позиций меньше 'amount'");
            SortCellsByCenter(cells, room.Center);
            for (int i = 0; i < amount; i++)
                yield return gridMap.GetScaledFloorCell(cells[i]);
        }

        private List<Vector2Int> GetAvailableCells(Room room)
        {
            var cells = new List<Vector2Int>();
            for (int y = 0; y < room.Height; y++)
                for (int x = 0; x < room.Width; x++)
                    if ((x + y) % 2 == 0)
                        cells.Add(new Vector2Int(room.X + x, room.Y + y));
            return cells;
        }

        private void SortCellsByCenter(List<Vector2Int> cells, Vector2Int center)
        {
            cells.Sort((a, b) =>
            {
                int da = (a - center).sqrMagnitude;
                int db = (b - center).sqrMagnitude;
                return da.CompareTo(db);
            });
        }
    }
}
