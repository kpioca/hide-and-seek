using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay.Characteristics;
using Gameplay.Characteristics;
using UnityEngine;

namespace Assets.Scripts.Gameplay.StatusEffect
{
    [Serializable]
    public struct StatBoolModifier
    {
        public StatTypeBool TypeBool;
        public bool Value;
    }
}