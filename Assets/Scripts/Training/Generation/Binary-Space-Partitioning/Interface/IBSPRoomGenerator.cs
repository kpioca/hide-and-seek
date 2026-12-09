using System.Collections.Generic;
using Training.Generation.Binary_Space_Partitioning.Model;
using Training.Generation.Model;

namespace Training.Generation.Binary_Space_Partitioning.Interface
{
    public interface IBSPRoomGenerator
    {
        void Initialize(int padding, int minRoomSize, bool squareRooms);

        List<Room> GenerateRooms(BSPNode root, int seed = 0);
    }
}