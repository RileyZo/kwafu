using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public class Region
    {
        /// <summary>
        /// 区域的名字。
        /// </summary>
        public string Name;

        /// <summary>
        /// 区域的ID。在整个存档中唯一。
        /// </summary>
        public int Id;

        /// <summary>
        /// 区域当前的人口数量。
        /// </summary>
        public int Population;

        public Region() { }

        public Region(MigrationRegion runningRegion)
        {
            Name = runningRegion.Name;
            Id = runningRegion.Id;
            Population = runningRegion.Population;
        }
    }
}
