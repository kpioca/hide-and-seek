using System.Collections.Generic;
using Training.Generation.Interface;
using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Corridor_Generator.Strategy
{
    public interface ICorridorPathStrategy
    {
        bool TryGenerate(ConnectionRoom connection, GridRect gridRect, IGridPathValidator validator,
            out GridPath path, int seed = 0);
    }
}