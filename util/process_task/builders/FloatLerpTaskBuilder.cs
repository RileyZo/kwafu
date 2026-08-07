using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
    public class FloatLerpTaskBuilder : LerpTaskBuilder<float>
    {
        public override LerpTask Build()
        {
            var task = new LerpTask
            {
                GetFrom = _getFrom,
                GetTo = _getTo,
                SetValue = _setValue,
                LerpFactor = _lerpFactor,
                Threshold = _threshold
            };

            return task;
        }
    }
}
