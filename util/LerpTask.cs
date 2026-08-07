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

        /// <summary>
        /// 预期的插值时间。用于计算插值速度。默认值为1.0秒。
        /// </summary>
        public float ExpectedTime { get; set; } = 1.0f;

        /// <summary>
        /// 插值停止的阈值。当当前值与目标值的差值小于等于此阈值时，插值任务将停止。默认值为0.01。
        /// </summary>
        public float Threshold { get; set; } = 0.01f;

        /// <summary>
        /// 获取起始值的委托函数。返回值为当前插值的起始值。
        /// </summary>
        public Func<float> GetFrom { get; set; }

        /// <summary>
        /// 获取目标值的委托函数。返回值为当前插值的目标值。
        /// </summary>
        public Func<float> GetTo { get; set; }

        /// <summary>
        /// 设置当前插值值的委托函数。传入参数为当前插值的值。
        /// </summary>
        public Action<float> SetValue { get; set; }

        protected float CurrentValue { get; set; }
        protected float ElapsedTime { get; set; }

        private TaskDelegate _taskDelegate;
        private StopConditionDelegate _stopConditionDelegate;

        // 初始化时设置任务和停止条件委托
        public override void _Ready()
        {
            base._Ready();
            _taskDelegate = OnLerpUpdate;
            _stopConditionDelegate = CheckStop;
            base.Task = _taskDelegate;
            base.StopCondition = _stopConditionDelegate;
        }

        /// <summary>
        /// 开始插值任务。必须在调用此方法前设置<see cref="GetFrom"/>, <see cref="GetTo"/>和<see cref="SetValue"/>委托函数。
        /// </summary>
        /// <param name="processType">插值进程类型</param>
        public new void Start(ProcessType processType)
        {
            ElapsedTime = 0f;
            CurrentValue = GetFrom?.Invoke() ?? 0f;
            // 初始值也传回一次，确保状态同步
            SetValue?.Invoke(CurrentValue);
            base.Start(processType);
            EmitSignal(SignalName.LerpStarted);
        }

        // 更新插值任务。根据当前时间和目标值计算新的插值值，并调用<see cref="SetValue"/>回调函数设置新值。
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

        // 检查是否达到停止条件。若当前值与目标值的差值小于等于阈值，则返回true，表示任务可以停止。
        protected virtual bool CheckStop()
        {
            if (GetTo == null) return true;
            return Mathf.Abs(GetTo() - CurrentValue) <= Threshold;
        }
    }
}
