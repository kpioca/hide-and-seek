using System;
using UnityEngine;

namespace Training.Generation.Connection_Generator
{
    [Serializable]
    public class ExtraConnectionSettings
    {
        [field: SerializeField] public int MaxExtraConnections { get; private set; } = 6;
        [field: SerializeField] public int MaxConnectionsPerRoom { get; private set;} = 4;
        [field: SerializeField] public int MaxConnectionDistance { get; private set; } = 40;
    }
}