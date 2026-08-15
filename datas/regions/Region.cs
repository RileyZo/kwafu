using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public struct Region
    {
        /// <summary>
        /// 区域的名字。
        /// </summary>
        public string Name;

        /// <summary>
        /// 区域的ID。
        /// </summary>
        public int Id;

        /// <summary>
        /// 区域当前的人口数量。
        /// </summary>
        public int Population;

        /// <summary>
        /// 区域所位于的迁徙树。
        /// </summary>
        public MigrationTree Tree;

        /// <summary>
        /// 区域的建筑图。
        /// </summary>
        public BuildingGraph BuildingGraph;
    }
}
