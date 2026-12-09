using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Gameplay.Characteristics;
using Assets.Scripts.Gameplay.StatusEffect;
using UnityEngine;

namespace Gameplay.Characteristics
{
    /// <summary>
    /// Bool характеристика (меняется только через модификаторы)
    /// </summary>
    public class StatBool: StatPermanent<bool>
    {
        protected StatTypeBool TypeBool;
        
        private readonly List<StatBoolModifier> _modifiers = new();
        
        public StatBool(StatTypeBool typeBool, bool initialValue) : base(initialValue)
        {
            TypeBool = typeBool;
            BaseValue = initialValue;
        }

        public override bool BaseValue
        {
            get => _baseValue;
            set
            {
                _baseValue = value;
                RecalculateValue();
            }
        }

        public override bool Value
        {
            get => _value.Value;
            protected set
            {
                _value.Value = value;
            }
        }

        public void AddModifier(StatBoolModifier modifier)
        {
            _modifiers.Add(modifier);
            RecalculateValue();
        }
        public bool RemoveModifier(StatBoolModifier modifier)
        {
            if (!_modifiers.Remove(modifier))
                return false;
            RecalculateValue();
            return true;
        }

        public void ClearModifiers()
        {
            _modifiers.Clear();
            RecalculateValue();
        }
        protected void RecalculateValue()
        {
            Value = _modifiers != null &&
                    _modifiers.Count > 0 &&
                    !_modifiers.Select(_modifier => _modifier.Value).Contains(false);
        }
    }
}