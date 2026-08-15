using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public struct MigrationTree
    {
        /// <summary>
        /// 迁徙进度，值域[0, 1.0f]。表示迁徙树距离日出线的距离与背阳面区域长度之比。
        /// </summary>
        public float MigrationProgress;
    }
}
