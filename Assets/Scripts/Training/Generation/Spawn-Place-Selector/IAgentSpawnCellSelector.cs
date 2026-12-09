using System.Collections.Generic;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Spawn_Place_Selector
{
    public interface IAgentSpawnCellSelector
    {
        IEnumerable<Vector3> GetSpawnPositions(Room room, GridMap gridMap, int amount);
    }
}