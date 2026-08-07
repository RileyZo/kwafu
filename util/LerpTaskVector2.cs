using Godot;
using SunriseSunset;
using System;
using static SunriseSunset.ProcessTask;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class LerpTaskVector2 : ProcessTask
    {
        /// <summary>
        /// 插值停止的阈值。当当前值与目标值的差值小于等于此阈值时，插值任务将停止。默认值为0.01。
        /// </summary>
        public float Threshold { get; set; } = 0.01f;

        /// <summary>
        /// 插值系数。
        /// </summary>
        public float LerpFactor { get; set; } = 1.0f;

        /// <summary>
        /// 获取起始值的委托函数。返回值为当前插值的起始值。
        /// </summary>
        public Func<Vector2> GetFrom { get; set; }

        /// <summary>
        /// 获取目标值的委托函数。返回值为当前插值的目标值。
        /// </summary>
        public Func<Vector2> GetTo { get; set; }

        /// <summary>
        /// 设置当前插值值的委托函数。传入参数为当前插值的值。
        /// </summary>
        public Action<Vector2> SetValue { get; set; }

        public float ElapsedTime { get; private set; }

        // 初始化时设置任务和停止条件委托
        public override void _Ready()
        {
            base._Ready();
            base.Task = OnLerpUpdate;
            base.StopCondition = CheckStop;
        }

        /// <summary>
        /// 开始插值任务。必须在调用此方法前设置<see cref="GetFrom"/>, <see cref="GetTo"/>和<see cref="SetValue"/>委托函数。
        /// </summary>
        /// <param name="processType">插值进程类型</param>
        public override void Start(ProcessType processType)
        {
            ElapsedTime = 0f;
            base.Start(processType);
        }

        // 更新插值任务。根据当前时间和目标值计算新的插值值，并调用<see cref="SetValue"/>回调函数设置新值。
        private void OnLerpUpdate(double delta)
        {
            // 插值并重新赋值
            SetValue(GetFrom().Lerp(GetTo(), (float)delta * LerpFactor));

            ElapsedTime += (float)delta;
        }

        // 检查是否达到停止条件。若当前值与目标值的差值小于等于阈值，则返回true，表示任务可以停止。
        private bool CheckStop()
        {
            return GetFrom().DistanceTo(GetTo()) <= Threshold;
        }
    }
}
