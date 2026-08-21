using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    public partial class TaskData : RefCounted
    {
        public string Name { get; set; }//任务名称
        public string Type { get; set; }//任务类型
        public float Progress { get; set; }//任务进度
        public int ExecutionTime { get; set; }//执行时间
        public string Description { get; set; }//任务描述
        public bool IsCompleted { get; set; } = false;//任务是否完成
    }
}
