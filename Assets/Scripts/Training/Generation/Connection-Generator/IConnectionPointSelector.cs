using Training.Generation.Model;
using UnityEngine;

namespace Training.Generation.Connection_Generator
{
    public interface IConnectionPointSelector
    {
        (Vector2Int First, Vector2Int Second) FindClosestExternalPoints(Room first,
            Room second);
    }
}