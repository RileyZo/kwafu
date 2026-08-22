using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public struct BuildingGraph
    {
        /// <summary>
        /// 图的所有节点。
        /// </summary>
        public GraphNode[] Nodes;

        /// <summary>
        /// 图的所有边。
        /// </summary>
        public GraphEdge[] Edges;
    }
}
