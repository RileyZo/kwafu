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
        /// 节点位置。
        /// </summary>
        public int BearWeight;

        /// <summary>
        /// 该节点是否接入建造范围。
        /// </summary>
        public bool Unlock;

        /// <summary>
        /// 该节点建造的建筑。
        /// </summary>
        public Building? Building;
        
    }
}
