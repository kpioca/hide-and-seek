using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay.Characteristics;
using UniRx;
using UnityEngine;

namespace Gameplay.Characteristics
{
    /// <summary>
    /// Числовая характеристика (может меняться через Value)
    /// </summary>
    public class StatNum: Stat<float>
    {
        protected StatTypeNum Num;

        public float Value
        {
            get => _value.Value;
            set
            {
                _value.Value = Mathf.Clamp(value, 0, MaxValue);
                if(value <= 0)
                    MinValueReached?.Invoke();
                else if(value >= MaxValue)
                    MaxValueReached?.Invoke();
            }
        }
        
        public float MaxValue
        {
            get
            {
                if (_maxPermanentBorder != null)
                    return _maxPermanentBorder.Value;
                return float.MaxValue;
            }
        }
        
        private readonly StatPermanentNum _maxPermanentBorder;
        private List<IDisposable> _borderSubscription = new();
        
        public event Action MinValueReached;
        public event Action MaxValueReached;
        
        public StatNum(float initialValue, StatTypeNum num, StatPermanentNum maxPermanentBorder) : base(initialValue)
        {
            Num = num;
            _maxPermanentBorder = maxPermanentBorder;
            SubscribeToStatBorder(maxPermanentBorder);
        }
        
        public override void Dispose()
        {
            base.Dispose();
            UnSubscribeFromStatBorder();
        }
        
        #region Subscribe Methods

        private void SubscribeToStatBorder(StatPermanentNum permanentBorder)
        {
            UnSubscribeFromStatBorder();
            if (permanentBorder != null)
            {
                permanentBorder.ValueReactive
                    .Subscribe(value => Value = Value)
                    .AddTo(_borderSubscription);
            }
        }
        
        private void UnSubscribeFromStatBorder()
        {
            foreach (var disposable in _borderSubscription)
            {
                disposable.Dispose();
            }
            _borderSubscription.Clear();
        }
        #endregion
    }
}