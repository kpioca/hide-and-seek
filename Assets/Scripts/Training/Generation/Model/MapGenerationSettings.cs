using System;
using Training.Generation.Connection_Generator;

namespace Training.Generation.Model
{
    [Serializable]
    public class MapGenerationSettings
    {
        public int Width { get; set; } = 60;
        public int Height { get; set; } = 60;
        
        public bool GenerateOneRoom { get; set; } = true;
        public int MinPartitionSize { get; set; } = 10;
        public int RoomPadding { get; set; } = 1;
        public int MaxDepth { get; set; } = 8;
        public int CorridorWidth { get; set; } = 3;
        public bool SquareRooms { get; set; } = false;
        public bool GenerateExtraConnections { get; set; } = true;
        public int Seed { get; set; } = 0;
        
        public ExtraConnectionSettings ExtraConnectionSettings { get; set; }
    }
}