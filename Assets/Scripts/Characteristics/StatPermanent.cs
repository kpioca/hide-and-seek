using System;
using Assets.Scripts.Gameplay.Characteristics;

namespace Gameplay.Characteristics
{
    /// <summary>
    /// Характеристика, которая меняется только через модификаторы
    /// </summary>
    public abstract class StatPermanent<T>: Stat<T> where T : struct, IConvertible, IComparable<T>
    {
        protected T _baseValue;
        public abstract T BaseValue { get; set; }
        public abstract T Value { get; protected set; }

        public StatPermanent(T initialValue) : base(initialValue)
        {
            _baseValue = initialValue;
        }
    }
}