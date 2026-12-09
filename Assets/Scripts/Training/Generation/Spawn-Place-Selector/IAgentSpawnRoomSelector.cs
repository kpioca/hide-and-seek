using Training.Generation.Model;

namespace Training.Generation.Spawn_Place_Selector
{
    public interface IAgentSpawnRoomSelector
    {
        (Room seekerRoom, Room hiderRoom) SelectSpawnRooms(RoomMap roomMap);
    }
}