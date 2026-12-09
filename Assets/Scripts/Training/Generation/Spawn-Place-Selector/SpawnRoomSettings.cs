using System;

namespace Training.Generation.Spawn_Place_Selector
{
    [Serializable]
    public class SpawnRoomSettings
    {
        /// <summary>
        /// Минимальный размер комнаты подходящей для спавна (nxn)
        /// </summary>
        public int MinRoomSize { get; set; } = 5;
    }
}