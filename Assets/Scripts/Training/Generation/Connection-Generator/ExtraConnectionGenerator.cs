using System.Collections.Generic;
using System.Linq;
using Training.Generation.Model;
using UnityEngine;
using Zenject;

namespace Training.Generation.Connection_Generator
{
    /*
     *  1. Создать все возможные пары комнат.
        2. Убрать пары, которые уже соединены.
        3. Отсортировать оставшиеся пары по расстоянию между комнатами.
        4. По очереди выбирать ближайшую допустимую пару.
        5. Найти точки соединения через IConnectionPointSelector.
        6. Добавить связь, если не превышены ограничения.
        7. Повторять, пока не достигнут лимит.
     */
    
    /// <summary>
    /// Генератор дополнительных соединений (жадный алгоритм)
    /// </summary>
    public sealed class ExtraConnectionGenerator: IExtraConnectionGenerator
    {
        [Inject] private IConnectionPointSelector _connectionPointSelector;
        
        public IReadOnlyList<ConnectionRoom> Generate(IReadOnlyList<Room> rooms, 
            IReadOnlyCollection<ConnectionRoom> existingConnections, ExtraConnectionSettings settings)
        {
            List<ConnectionRoom> extraConnections = new();
            
            var connectDict = ConnectionRoom.GetAllConnections(existingConnections);
            
            var pairs = SortPairsByDistance(
                RemoveConnectedPairs(
                    GetAllPairs(rooms), existingConnections)
                );
            int counter = 0;
            int n = Mathf.Min(pairs.Count, settings.MaxExtraConnections);
            foreach (var pair in pairs)
            {
                if(IsPairBad(pair, connectDict, settings))
                    continue;
                (Vector2Int pointA, Vector2Int pointB) = 
                    _connectionPointSelector.FindClosestExternalPoints(pair.roomA, pair.roomB);
                ConnectionRoom connection = new(pair.roomA, pair.roomB, 
                    new ConnectionPoint(pointA), new ConnectionPoint(pointB));
                ConnectionRoom.AddConnectionToDictionary(connectDict, connection);
                extraConnections.Add(connection);
                if(counter++ >= n)
                    break;
            }
            return extraConnections;
        }

        private List<(Room roomA, Room roomB)> GetAllPairs(IReadOnlyList<Room> rooms)
        {
            List<(Room roomA, Room roomB)> pairs = new();
            for (int i = 0; i < rooms.Count; i++)
                for (int j = i+1; j < rooms.Count; j++)
                    pairs.Add((rooms[i], rooms[j]));
            return pairs;
        }

        private List<(Room roomA, Room roomB)> RemoveConnectedPairs(List<(Room roomA, Room roomB)> pairs,
            IReadOnlyCollection<ConnectionRoom> existingConnections)
        {
            pairs.RemoveAll(pair =>
                existingConnections.Count(connection => connection.FirstRoom == pair.roomA && connection.SecondRoom == pair.roomB ||
                                                        connection.FirstRoom == pair.roomB && connection.SecondRoom == pair.roomA
                                                        ) 
                > 0
                );
            return pairs;
        }

        private bool IsPairBad((Room roomA, Room roomB) pair, 
            Dictionary<Room, List<ConnectionRoom>> existingConnections, ExtraConnectionSettings settings)
        {
            return (existingConnections.ContainsKey(pair.roomA) &&
                   existingConnections[pair.roomA].Count > settings.MaxConnectionsPerRoom) ||
                   (existingConnections.ContainsKey(pair.roomB) &&
                   existingConnections[pair.roomB].Count > settings.MaxConnectionsPerRoom) ||
                   GetDistance(pair.roomA, pair.roomB) > settings.MaxConnectionDistance;
        }

        private List<(Room roomA, Room roomB)> SortPairsByDistance(List<(Room roomA, Room roomB)> pairs)
        {
            pairs.Sort((pairA, pairB) =>
                (GetDistance(pairA.roomA, pairA.roomB)
                    .CompareTo(
                        GetDistance(pairB.roomA, pairB.roomB)
                        )
                ));
            return pairs;
        }

        private float GetDistance(Room first, Room second)
        {
            return first.Bounds.DistanceTo(second.Bounds);
        }
    }
}