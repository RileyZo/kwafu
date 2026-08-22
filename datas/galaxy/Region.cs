using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public class Region(MigrationRegion runningRegion)
    {
        /// <summary>
        /// 区域的名字。
        /// </summary>
        public string Name = runningRegion.Name;

        /// <summary>
        /// 区域的ID。在整个存档中唯一。
        /// </summary>
        public int Id = runningRegion.Id;

        /// <summary>
        /// 区域当前的人口数量。
        /// </summary>
        public int Population = runningRegion.Population;
    }
}
