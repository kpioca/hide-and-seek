using System;
using Training.Generation.Connection_Generator;
using UnityEngine;

namespace Training.Generation.Model
{
    [Serializable]
    public class MapGenerationSettings
    {
        [field: SerializeField] public int Width { get; set; } = 60;
        [field: SerializeField] public int Height { get; set; } = 60;
        
        [field: SerializeField] public bool GenerateOneRoom { get; set; } = true;
        [field: SerializeField] public int MinPartitionSize { get; set; } = 10;
        [field: SerializeField] public int RoomPadding { get; set; } = 1;
        [field: SerializeField] public int MaxDepth { get;  set; } = 8;
        [field: SerializeField] public int CorridorWidth { get; set; } = 3;
        [field: SerializeField] public bool SquareRooms { get;  set; } = false;
        [field: SerializeField] public bool GenerateExtraConnections { get; set; } = true;
        [field: SerializeField] public int Seed { get; set; } = 0;
        
        [field: SerializeField] public ExtraConnectionSettings ExtraConnectionSettings { get; set; }
    }
}