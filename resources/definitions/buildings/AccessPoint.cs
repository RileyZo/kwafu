using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class AccessPoint : Building
	{
		/// <summary>
        /// 最大工人数。
        /// </summary>
		[Export] public int MaxWoker;
		
        /// <summary>
        /// 未计算加成的基础加工时长。
        /// </summary>
        [Export] public float BaseTimeConsuming;

        /// <summary>
        /// 计算加成后不能低于的最低加工时长。
        /// </summary>
        [Export] public float MinTimeConsuming;

        /// <summary>
        /// 输入材料表。
        /// </summary>
        [Export] public Dictionary<Good, int> InputMatters;

        /// <summary>
        /// 输出材料表。
        /// </summary>
        [Export] public Dictionary<Good, int> OutputMatters;
	}
}
