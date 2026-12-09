using System.Collections.Generic;
using Training.Generation.Model;

namespace Training.Generation.Connection_Generator
{
    public interface IExtraConnectionGenerator
    {
        IReadOnlyList<ConnectionRoom> Generate(
            IReadOnlyList<Room> rooms,
            IReadOnlyCollection<ConnectionRoom> existingConnections, ExtraConnectionSettings settings);
    }
}