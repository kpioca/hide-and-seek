using System;
using System.Collections.Generic;
using Training.Generation.Model;
using Zenject;

namespace Training.Generation.Spawn_Place_Selector
{
    public class AgentSpawnRoomSelector: IAgentSpawnRoomSelector
    {
        [Inject] private SpawnRoomSettings _settings;
        
        public (Room seekerRoom, Room hiderRoom) SelectSpawnRooms(RoomMap roomMap)
        {
            if (roomMap.Rooms.Count <= 1)
                throw new InvalidOperationException ("Для выполнения операции требуется минимум 2 комнаты");
            var pairs = 
                SortPairsByDistance(
                    GetAllPairs(roomMap.Rooms)
                    );
            foreach (var pair in pairs)
            {
                if(IsPairBad(pair))
                    continue;
                return (pair.roomA, pair.roomB);
            }
            throw new InvalidOperationException ("Не было найдено ни одной пары для выполнения операции");
        }
        
        private List<(Room roomA, Room roomB)> GetAllPairs(IReadOnlyList<Room> rooms)
        {
            List<(Room roomA, Room roomB)> pairs = new();
            for (int i = 0; i < rooms.Count; i++)
                for (int j = i+1; j < rooms.Count; j++)
                    pairs.Add((rooms[i], rooms[j]));
            return pairs;
        }
        
        /// <summary>
        /// Сортировка пар по убыванию расстояния
        /// </summary>
        /// <param name="pairs"></param>
        /// <returns></returns>
        private List<(Room roomA, Room roomB)> SortPairsByDistance(List<(Room roomA, Room roomB)> pairs)
        {
            pairs.Sort((pairA, pairB) =>
                (GetDistance(pairB.roomA, pairB.roomB)
                    .CompareTo(
                        GetDistance(pairA.roomA, pairA.roomB)
                    )
                ));
            return pairs;
        }
        
        private float GetDistance(Room first, Room second)
        {
            return first.Bounds.DistanceTo(second.Bounds);
        }

        private bool IsPairBad((Room roomA, Room roomB) pair)
        {
            if(pair.roomA.Height < _settings.MinRoomSize ||
               pair.roomA.Width < _settings.MinRoomSize ||
               pair.roomB.Height < _settings.MinRoomSize ||
               pair.roomB.Width < _settings.MinRoomSize)
                return true;
            return false;
        }
    }
}