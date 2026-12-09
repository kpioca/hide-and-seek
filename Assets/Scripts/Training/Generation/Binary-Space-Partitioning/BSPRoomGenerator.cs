using System.Collections.Generic;
using Training.Generation.Binary_Space_Partitioning.Interface;
using Training.Generation.Binary_Space_Partitioning.Model;
using Training.Generation.Model;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Training.Generation.Binary_Space_Partitioning
{
    public class BSPRoomGenerator: IBSPRoomGenerator
    {
        private int _padding;
        private int _minRoomSize;
        private bool _squareRooms;

        public void Initialize(int padding, int minRoomSize, bool squareRooms)
        {
            _padding = padding;
            _minRoomSize = minRoomSize;
            _squareRooms = squareRooms;
        }

        public List<Room> GenerateRooms(BSPNode root, int seed = 0)
        {
            if(seed != 0)
                Random.InitState(seed);
            
            var rooms = new List<Room>();
            GenerateRoomRecursive(root, rooms);
            return rooms;
        }

        private void GenerateRoomRecursive(BSPNode node, List<Room> rooms)
        {
            if (!node.IsLeaf)
            {
                GenerateRoomRecursive(node.Left, rooms);
                GenerateRoomRecursive(node.Right, rooms);
                return;
            }

            if (TryCreateRoom(node.Bounds, out var room))
            {
                node.SetRoom(room);
                rooms.Add(room);
            }
        }

        private bool TryCreateRoom(GridRect partition, out Room room)
        {
            room = default;

            int availableWidth = partition.Width - _padding * 2;
            int availableHeight = partition.Height - _padding * 2;

            if (_squareRooms)
            {
                int roomSize = Mathf.Min(availableWidth, availableHeight);
                availableWidth = roomSize;
                availableHeight = roomSize;
            }
            
            if(availableWidth < _minRoomSize || availableHeight < _minRoomSize)
                return false;

            int width = Random.Range(_minRoomSize, availableWidth + 1);
            int height = Random.Range(_minRoomSize, availableHeight + 1);
            
            int availableX = availableWidth - width;
            int availableY = availableHeight - height;

            int offsetX = _padding;
            int offsetY = _padding;

            if (availableX > 0)
                offsetX += Random.Range(0, availableX + 1);
            if (availableY > 0)
                offsetY += Random.Range(0, availableY + 1);
            
            var roomBounds = new GridRect(partition.X + offsetX, partition.Y + offsetY,
                width, height);
            room = new Room(roomBounds);
            return true;
        }
    }
}