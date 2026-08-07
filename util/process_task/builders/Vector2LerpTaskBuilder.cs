using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
    public class Vector2LerpTaskBuilder : LerpTaskBuilder<Vector2>
    {
        public override LerpTaskVector2 Build()
        {
            var task = new LerpTaskVector2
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
