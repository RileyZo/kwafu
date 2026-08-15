using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public struct GraphEdge
    {
        /// <summary>
        /// 该边的源节点ID。
        /// </summary>
        public int SourceNodeId;

        /// <summary>
        /// 该边的目标节点ID。
        /// </summary>
        public int TargetNodeId;

        /// <summary>
        /// 在该边上建造道路的成本。应存储原始值，反序列化后再根据科技等重新计算效果值。
        /// </summary>
        public float Cost;
    }
}
