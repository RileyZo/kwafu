using Godot;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class LivingBuilding : Building
	{
		/// <summary>
		/// 未计算加成的基础人口容量。
		/// </summary>
		[Export] public int BaseResidence;

		/// <summary>
		/// 计算加成后不能超过的最大人口容量。
		/// </summary>
		[Export] public int MaxResidence;
	}
}
