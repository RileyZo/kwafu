using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public struct Building
    {
        /// <summary>
        /// 建筑类型ID。表示该建筑为何种类型。
        /// </summary>
        public int TypeId;

        /// <summary>
        /// 建筑等级。
        /// </summary>
        public int Level;
        
        /// <summary>
        /// 节点ID。表示该建筑在建造图中的位置。
        /// </summary>
        public int NodeId;
    }
}
