using System;

namespace SunriseSunset
{
    public class LerpTaskBuilder<T>
    {
        protected Func<T> _getFrom;
        protected Func<T> _getTo;
        protected Action<T> _setValue;
        protected float _lerpFactor = 1.0f;
        protected float _threshold = 0.01f;

        public LerpTaskBuilder<T> WithFrom(Func<T> getFrom)
        {
            _getFrom = getFrom ?? throw new ArgumentNullException(nameof(getFrom));
            return this;
        }

        public LerpTaskBuilder<T> WithFrom(T fromValue)
        {
            return WithFrom(() => fromValue);
        }

        public LerpTaskBuilder<T> WithTo(Func<T> getTo)
        {
            _getTo = getTo ?? throw new ArgumentNullException(nameof(getTo));
            return this;
        }

        public LerpTaskBuilder<T> WithTo(T toValue)
        {
            return WithTo(() => toValue);
        }

        public LerpTaskBuilder<T> WithSetValue(Action<T> setValue)
        {
            _setValue = setValue ?? throw new ArgumentNullException(nameof(setValue));
            return this;
        }

        public LerpTaskBuilder<T> WithLerpFactor(float lerpFactor)
        {
            _lerpFactor = lerpFactor;
            return this;
        }

        public LerpTaskBuilder<T> WithThreshold(float threshold)
        {
            _threshold = threshold;
            return this;
        }

        public virtual ProcessTask Build()
        {
            throw new InvalidOperationException("Use specific builder (FloatLerpTaskBuilder or Vector2LerpTaskBuilder)");
        }
    }

    public class LerpTaskBuilder
    {
        public static FloatLerpTaskBuilder CreateFloat() => new FloatLerpTaskBuilder();
        public static Vector2LerpTaskBuilder CreateVector2() => new Vector2LerpTaskBuilder();
    }
}
