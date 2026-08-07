using Godot;
using SunriseSunset;
using System;
using static SunriseSunset.ProcessTask;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class LerpTaskVector2 : LerpTask
    {
        private new readonly Func<float> GetFrom;

        private new readonly Func<float> GetTo;

        private new readonly Action<float> SetValue;

        /// <summary>
        /// 获取起始值的委托函数。返回值为当前插值的起始值。
        /// </summary>
        public Func<Vector2> GetFromVector2 { get; set; }

        /// <summary>
        /// 获取目标值的委托函数。返回值为当前插值的目标值。
        /// </summary>
        public Func<Vector2> GetToVector2 { get; set; }

        /// <summary>
        /// 设置当前插值值的委托函数。传入参数为当前插值的值。
        /// </summary>
        public Action<Vector2> SetValueVector2 { get; set; }

        private Vector2 _currentVector2;

        /// <summary>
        /// 开始插值过程。必须在调用此方法之前设置 GetFromVector2、GetToVector2 和 SetValueVector2 委托函数。
        /// </summary>
        /// <param name="processType">插值进程类型</param>
        /// <exception cref="InvalidOperationException"></exception>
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

        // 插值更新逻辑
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

        // 检查是否达到停止条件。若当前值与目标值的距离小于等于阈值，则返回true，表示任务可以停止。
        protected override bool CheckStop()
        {
            if (GetToVector2 == null) return true;
            return _currentVector2.DistanceTo(GetToVector2()) <= Threshold;
        }
    }
}
