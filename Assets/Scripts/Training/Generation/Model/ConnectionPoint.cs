using UnityEngine;

namespace Training.Generation.Model
{
    public readonly struct ConnectionPoint
    {
        public readonly Vector2Int Position;

        public ConnectionPoint(Vector2Int position)
        {
            Position = position;
        }
    }
}