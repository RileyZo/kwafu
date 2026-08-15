using Godot;
using SunriseSunset;

namespace SunriseSunset.Data
{
    public struct Planet
    {
        /// <summary>
        /// 公转相位。表示当前行星在轨道上已经公转的弧度。
        /// </summary>
        public double OrbitPhase;

        /// <summary>
        /// 自转弧度。
        /// </summary>
        public float Rotation;
    }
}
