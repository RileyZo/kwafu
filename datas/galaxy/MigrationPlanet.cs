using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public struct MigrationPlanet
    {
        /// <summary>
        /// 公转相位。表示行星在公转轨道上从原点到当前位置经过的角度。
        /// </summary>
        public double OrbitPhase;

        /// <summary>
        /// 自转角度。
        /// </summary>
        public float Rotation;

        /// <summary>
        /// 区域数据。
        /// </summary>
        public Region[] Regions;
    }
}
