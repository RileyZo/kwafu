using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public struct GraphNode
    {
        /// <summary>
        /// 节点的ID。
        /// </summary>
        public int Id;
        /// <summary>
        /// 节点位置。
        /// </summary>
        public Vector2 Position;

        /// <summary>
        /// 在该节点建造建筑的成本。应存储原始值，反序列化后再根据科技等效果重新计算效果值。
        /// </summary>
        public float Cost;

        /// <summary>
        /// 该节点建造的建筑。
        /// </summary>
        public Building Building;
    }
}
