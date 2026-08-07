using Godot;
using SunriseSunset;
using System;
using static SunriseSunset.ProcessTask;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class LerpTaskVector2 : LerpTask
    {
        private new Func<float> GetFrom
        {
            get => throw new InvalidOperationException("Use GetFromVector2 instead");
            set => throw new InvalidOperationException("Use GetFromVector2 instead");
        }

        private new Func<float> GetTo
        {
            get => throw new InvalidOperationException("Use GetToVector2 instead");
            set => throw new InvalidOperationException("Use GetToVector2 instead");
        }

        private new Action<float> SetValue
        {
            get => throw new InvalidOperationException("Use SetValueVector2 instead");
            set => throw new InvalidOperationException("Use SetValueVector2 instead");
        }

        public Func<Vector2> GetFromVector2 { get; set; }
        public Func<Vector2> GetToVector2 { get; set; }

        /// <summary>
        /// 每帧插值完成后调用，将 Vector2 结果传回调用方
        /// </summary>
        public Action<Vector2> SetValueVector2 { get; set; }

        private Vector2 _currentVector2;

        public Vector2 CurrentVector2
        {
            get => _currentVector2;
            private set => _currentVector2 = value;
        }

        public new void Start(ProcessType processType)
        {
            if (GetFromVector2 == null)
                throw new InvalidOperationException("GetFromVector2 must be set before starting");

            _currentVector2 = GetFromVector2();
            SetValueVector2?.Invoke(_currentVector2);
            ElapsedTime = 0f;

            ((ProcessTask)this).Start(processType);
            EmitSignal(SignalName.LerpStarted);
        }

        protected override void OnLerpUpdate(double delta)
        {
            float deltaFloat = (float)delta;

            if (GetToVector2 == null)
            {
                Stop();
                return;
            }

            Vector2 to = GetToVector2();
            float distance = _currentVector2.DistanceTo(to);

            if (distance <= Threshold)
            {
                _currentVector2 = to;
                SetValueVector2?.Invoke(_currentVector2);
                Stop();
                return;
            }

            const float decayFactor = 10.0f;
            float t = 1.0f - Mathf.Exp(-deltaFloat * decayFactor / ExpectedTime);
            t = Mathf.Min(t, 1.0f);

            _currentVector2 = _currentVector2.Lerp(to, t);
            SetValueVector2?.Invoke(_currentVector2);

            if (_currentVector2.DistanceTo(to) <= Threshold)
            {
                _currentVector2 = to;
                SetValueVector2?.Invoke(_currentVector2);
                EmitSignal(SignalName.LerpCompleted);
                Stop();
            }

            ElapsedTime += deltaFloat;
        }

        protected override bool CheckStop()
        {
            if (GetToVector2 == null) return true;
            return _currentVector2.DistanceTo(GetToVector2()) <= Threshold;
        }
    }
}
