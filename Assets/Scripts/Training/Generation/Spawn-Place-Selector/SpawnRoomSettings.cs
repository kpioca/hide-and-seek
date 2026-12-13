using System;
using UnityEngine;

namespace Training.Generation.Spawn_Place_Selector
{
    [Serializable]
    public class SpawnRoomSettings
    {
        /// <summary>
        /// Минимальный размер комнаты подходящей для спавна (nxn)
        /// </summary>
        [SerializeField] private int _minRoomSize = 5;
        public int MinRoomSize => _minRoomSize;
    }
}