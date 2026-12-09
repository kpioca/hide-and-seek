using System;
using UniRx;

namespace Assets.Scripts.Gameplay.Characteristics
{
    public abstract partial class Stat<T>: IDisposable where T : struct, IConvertible, IComparable<T>
    {
        protected ReactiveProperty<T> _value = new();
        public IReadOnlyReactiveProperty<T> ValueReactive => _value;
        public Stat(T initialValue)
        {
            _value.Value = initialValue;
        }

        public virtual void Dispose()
        {
            _value?.Dispose();
        }
    }
}