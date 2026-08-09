using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class ProcessTask : Node
	{
        [Signal] public delegate void TaskStartedEventHandler();
        [Signal] public delegate void TaskCompletedEventHandler();

        public delegate void TaskDelegate(double delta);
        public delegate bool StopConditionDelegate();

        /// <summary>
        /// 进程类型。调用<see cref="Start"/>时传入此枚举值以决定任务附加到哪个进程。
        /// </summary>
        public enum ProcessType { Process, PhysicsProcess };

        /// <summary>
        /// 任务委托。每帧调用时将传入delta时间参数。
        /// </summary>
        public TaskDelegate Task { private get; set; }

        /// <summary>
        /// 停止条件委托。调用<see cref="Task"/>后将检查此委托返回值，若返回true则停止任务。
        /// </summary>
        public StopConditionDelegate StopCondition { private get; set; }

        // 初始禁用所有处理
        public override void _Ready()
        {
            SetProcess(false);
            SetPhysicsProcess(false);
        }

        /// <summary>
        /// 开始任务。根据传入的<paramref name="processType"/>参数决定附加到哪个进程。
        /// </summary>
        /// <param name="processType"></param>
        public virtual void Start(ProcessType processType)
        {
            if (processType == ProcessType.Process)
            {
                SetProcess(true);
                SetPhysicsProcess(false);
            }
            else if (processType == ProcessType.PhysicsProcess)
            {
                SetProcess(false);
                SetPhysicsProcess(true);
            }
            EmitSignal(SignalName.TaskStarted);
        }

        /// <summary>
        /// 停止任务。将禁用所有处理。
        /// </summary>
        public void Stop()
        {
            SetProcess(false);
            SetPhysicsProcess(false);
        }

        // 在渲染帧中执行任务
        public override void _Process(double delta)
        {
            if (StopCondition())
            {
                SetProcess(false);
                EmitSignal(SignalName.TaskCompleted);
            }
            Task(delta);
        }

        // 在物理帧中执行任务
        public override void _PhysicsProcess(double delta)
        {
            if (StopCondition())
            {
                SetPhysicsProcess(false);
                EmitSignal(SignalName.TaskCompleted);
            }
            Task(delta);
        }
    }
}
