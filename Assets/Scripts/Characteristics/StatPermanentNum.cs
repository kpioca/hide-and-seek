using System.Collections.Generic;
using Assets.Scripts.Gameplay.Characteristics;
using Assets.Scripts.Gameplay.StatusEffect;
using UnityEngine;

namespace Gameplay.Characteristics
{
    /// <summary>
    /// Числовая характеристика (не может меняться через Value, меняется только через модификаторы)
    /// </summary>
    public class StatPermanentNum: StatPermanent<float>
    {
        protected StatTypeNum Num;
        public override float BaseValue
        {
            get => _baseValue;
            set
            {
                _baseValue = Mathf.Clamp(value, 0, float.MaxValue);
                RecalculateValue();
            }
        }

        public override float Value
        {
            get => _value.Value;
            protected set
            {
                _value.Value = Mathf.Clamp(value, 0, float.MaxValue);
            }
        }
        
        private readonly List<StatFloatModifier> _modifiers = new();

        public StatPermanentNum(float initialValue, StatTypeNum num) : base(initialValue)
        {
            Num = num;
        }

        public virtual void AddModifier(StatFloatModifier modifier)
        {
            _modifiers.Add(modifier);
            RecalculateValue();
        }
        public virtual bool RemoveModifier(StatFloatModifier modifier)
        {
            if (!_modifiers.Remove(modifier))
                return false;
            RecalculateValue();
            return true;
        }

        public virtual void ClearModifiers()
        {
            _modifiers.Clear();
            RecalculateValue();
        }
        protected virtual void RecalculateValue()
        {
            Value = StatFloatModifier.CalculateModifiedValue(BaseValue, _modifiers);
        }
    }
}