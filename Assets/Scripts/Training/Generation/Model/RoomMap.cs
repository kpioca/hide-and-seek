using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Training.Generation.Model
{
    public class RoomMap
    {
        private List<Room> _rooms;
        public IReadOnlyList<Room> Rooms => _rooms;
        private List<ConnectionRoom> _connections;
        public IReadOnlyList<ConnectionRoom> Connections => _connections;
        private List<GridPath> _paths;
        public IReadOnlyList<GridPath> Paths => _paths;

        private Vector2Int _center;
        public Vector2Int Center => _center;
        public void Initialize(List<Room> rooms, List<ConnectionRoom> connections, List<GridPath> paths)
        {
            if (rooms == null)
                throw new ArgumentNullException(nameof(rooms));
            if (rooms.Count == 0)
                throw new ArgumentException("Список комнат не должен быть пустым.", nameof(rooms));
            _rooms = rooms;
            _connections = connections;
            _paths = paths;
            
            _center = GetCenter();
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new();
            stringBuilder.Append("/RoomMap/\nRooms:");
            for (int i = 0; i < _rooms.Count; i++)
                stringBuilder.Append($"\n{i+1}. {_rooms[i]}");
            stringBuilder.Append("Connections:");
            for (int i = 0; i < _connections.Count; i++)
                stringBuilder.Append($"\n{i+1}. {_connections[i]}");
            return stringBuilder.ToString();
        }

        private Vector2Int GetCenter()
        {
            return  _rooms
                        .SelectMany(room => room.Bounds.GetGridCells())
                        .Aggregate((a, b) => a + b) /
                    _rooms
                        .SelectMany(room => room.Bounds.GetGridCells())
                        .Count();
        }
    }
}