using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay.Characteristics;
using Gameplay.Characteristics;
using UnityEngine;

namespace Assets.Scripts.Gameplay.StatusEffect
{
    [Serializable]
    public struct StatFloatModifier
    {
        public enum ModifierType
        {
            none,
            /// <summary>
            /// Изменение базовой величины baseValue, на основании которой 
            /// рассчитывается новое значение величины
            /// <para>Общая формула: (baseValue * (1 + percentAdd) + flatSum) * percentMult</para>
            /// </summary>
            initialize,
            /// <summary>
            /// Какая величина добавляется к значению величины
            /// после применения percentAdd модификатора
            /// <para>Общая формула: (baseValue * (1 + percentAdd) + flatSum) * percentMult</para>
            /// </summary>
            flatAdd,
            /// <summary>
            /// Сколько процентов от базового значения добавляется к величине
            /// <para>Общая формула: (baseValue * (1 + percentAdd) + flatSum) * percentMult</para>
            /// </summary>
            percentAdd,
            /// <summary>
            /// Сколько процентов от значения, которое получается
            /// после применения всех других модификаторов
            /// добавляется к величине
            /// <para>Общая формула: (baseValue * (1 + percentAdd) + flatSum) * percentMult</para>
            /// </summary>
            percentMult
        }

        public StatTypeNum Num;
        public ModifierType TypeModifier;
        [Range(-100f, 100f)]
        public float Value;
        
        public static float CalculateModifiedValue(float baseValue, IEnumerable<StatFloatModifier> modifiers)
        {
            float flatSum = 0;
            float percentAdd = 0;
            float percentMult = 1;

            foreach (var mod in modifiers)
            {
                switch (mod.TypeModifier)
                {
                    case ModifierType.initialize:
                        baseValue = mod.Value;
                        break;
                    case ModifierType.flatAdd:
                        flatSum += mod.Value;
                        break;
                    case ModifierType.percentAdd:
                        percentAdd += mod.Value;
                        break;
                    case ModifierType.percentMult:
                        percentMult *= 1 + mod.Value;
                        break;
                }
            }

            return (baseValue * (1 + percentAdd) + flatSum) * percentMult;
        }

        public static float CalculateModifiedValue(float baseValue, StatFloatModifier modifier)
        {
            float flatSum = 0;
            float percentAdd = 0;
            float percentMult = 1;

            switch (modifier.TypeModifier)
            {
                case ModifierType.initialize:
                    baseValue = modifier.Value;
                    break;
                case ModifierType.flatAdd:
                    flatSum += modifier.Value;
                    break;
                case ModifierType.percentAdd:
                    percentAdd += modifier.Value;
                    break;
                case ModifierType.percentMult:
                    percentMult *= 1 + modifier.Value;
                    break;
            }

            return (baseValue * (1 + percentAdd) + flatSum) * percentMult;
        }
    }
}