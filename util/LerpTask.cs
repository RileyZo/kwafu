using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset
{
	[GlobalClass]
    public partial class LerpTask : ProcessTask
    {
        [Signal] public delegate void LerpStartedEventHandler();
        [Signal] public delegate void LerpCompletedEventHandler();

        public float ExpectedTime { get; set; } = 1.0f;
        public float Threshold { get; set; } = 0.01f;
        public Func<float> GetFrom { get; set; }
        public Func<float> GetTo { get; set; }

        /// <summary>
        /// 每帧插值完成后调用，将结果传回调用方
        /// </summary>
        public Action<float> SetValue { get; set; }

        protected float CurrentValue { get; set; }
        protected float ElapsedTime { get; set; }

        private TaskDelegate _taskDelegate;
        private StopConditionDelegate _stopConditionDelegate;

        public override void _Ready()
        {
            base._Ready();
            _taskDelegate = OnLerpUpdate;
            _stopConditionDelegate = CheckStop;
            base.Task = _taskDelegate;
            base.StopCondition = _stopConditionDelegate;
        }

        public new void Start(ProcessType processType)
        {
            ElapsedTime = 0f;
            CurrentValue = GetFrom?.Invoke() ?? 0f;
            // 初始值也传回一次，确保状态同步
            SetValue?.Invoke(CurrentValue);
            base.Start(processType);
            EmitSignal(SignalName.LerpStarted);
        }

        protected virtual void OnLerpUpdate(double delta)
        {
            float deltaFloat = (float)delta;

            if (GetTo == null)
            {
                Stop();
                return;
            }

            float to = GetTo();
            float diff = Mathf.Abs(to - CurrentValue);

            if (diff <= Threshold)
            {
                CurrentValue = to;
                SetValue?.Invoke(CurrentValue);
                Stop();
                return;
            }

            const float decayFactor = 3.0f;
            float t = 1.0f - Mathf.Exp(-deltaFloat * decayFactor / ExpectedTime);
            t = Mathf.Min(t, 1.0f);

            CurrentValue = Mathf.Lerp(CurrentValue, to, t);
            SetValue?.Invoke(CurrentValue);

            if (Mathf.Abs(to - CurrentValue) <= Threshold)
            {
                CurrentValue = to;
                SetValue?.Invoke(CurrentValue);
                EmitSignal(SignalName.LerpCompleted);
                Stop();
            }

            ElapsedTime += deltaFloat;
        }

        protected virtual bool CheckStop()
        {
            if (GetTo == null) return true;
            return Mathf.Abs(GetTo() - CurrentValue) <= Threshold;
        }
    }
}
