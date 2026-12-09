using System.Collections.Generic;

namespace Training.Generation.Model
{
    public readonly struct ConnectionRoom
    {
        public readonly Room FirstRoom;
        public readonly Room SecondRoom;
        
        public readonly ConnectionPoint FirstPoint;
        public readonly ConnectionPoint SecondPoint;

        public ConnectionRoom(Room firstRoom, Room secondRoom, ConnectionPoint firstPoint, ConnectionPoint secondPoint)
        {
            FirstRoom = firstRoom;
            SecondRoom = secondRoom;
            FirstPoint = firstPoint;
            SecondPoint = secondPoint;
        }
        
        public override string ToString()
        {
            return $"Connection | {FirstRoom} - {SecondRoom}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>Словарь всех связей, где ключ - это комната, а значение - множество всех его связей</returns>
        public static Dictionary<Room, List<ConnectionRoom>> GetAllConnections(IEnumerable<ConnectionRoom> connections)
        {
            var dict = new Dictionary<Room, List<ConnectionRoom>>();
            foreach (var connection in connections)
                AddConnectionToDictionary(dict, connection);
            return dict;
        }

        public static void AddConnectionToDictionary(Dictionary<Room, List<ConnectionRoom>> dict, ConnectionRoom connection)
        {
            if(dict.ContainsKey(connection.FirstRoom))
                dict[connection.FirstRoom].Add(connection);
            else dict[connection.FirstRoom] = new List<ConnectionRoom> { connection };

            if (dict.ContainsKey(connection.SecondRoom))
                dict[connection.SecondRoom].Add(connection);
            else dict[connection.SecondRoom] = new List<ConnectionRoom> { connection };
        }
    }
}