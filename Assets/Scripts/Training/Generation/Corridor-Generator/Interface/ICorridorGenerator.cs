using System.Collections.Generic;
using Training.Generation.Corridor_Generator.Strategy;
using Training.Generation.Model;

namespace Training.Generation.Corridor_Generator
{
    public interface ICorridorGenerator
    {
        bool TryGenerate(ConnectionRoom connection, int corridorWidth, out GridPath path, int seed = 0);
        bool TryGenerate(IEnumerable<ConnectionRoom> connections, int corridorWidth, 
            out List<GridPath> paths, int seed = 0);
    }
}