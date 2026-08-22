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
        /// 该边是否已修建。
        /// </summary>
        public bool AlreadyBuild;

    }
}
