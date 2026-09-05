using Godot;
using Godot.Collections;
using SunriseSunset;
using System;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class Building : Resource, IComparable<Building>
	{
		/// <summary>
		/// 显示在HUD中的建筑图标。
		/// </summary>
		[Export] public Texture2D Icon;

		/// <summary>
		/// 显示在建筑图中的建筑贴图。
		/// </summary>
		[Export] public Texture2D Texture;

		/// <summary>
		/// 建筑的名称。
		/// </summary>bug
		[Export] public string Name;

		/// <summary>
		/// 用于排序的顺序，值较高的建筑将排在值较低的建筑前面。允许相等。
		/// </summary>
		[Export] public int SortOrder = 0;


        /// <summary>
        /// 建筑的摘要介绍。
        /// </summary>
        [ExportGroup("Info")]
        [Export] public string Summary;

		/// <summary>
		/// 建筑的详细介绍
		/// </summary>
		[Export(PropertyHint.MultilineText)] public string Description;

		/// <summary>
		/// 建筑的额外介绍
		/// </summary>
		[Export(PropertyHint.MultilineText)] public string ExtraDescription;


		/// <summary>
		/// 建造建筑所需要的材料
		/// </summary>
		[ExportGroup("Build")]
		[Export] public Dictionary<Matter, int> Materials;

        /// <summary>
        /// 建筑的重量。
        /// </summary>
        [Export] public float Weight = 100.0f;

        /// <summary>
        /// 建造该建筑需要的时间
        /// </summary>
        [Export] public float BuildTime = 20.0f;

        /// <summary>
        /// 最大等级。
        /// </summary>
        [Export] public int MaxLevel = 3;

		/// <summary>
		/// 加成计算器与权重值。权重值之和应为1.0。
		/// </summary>
		[ExportGroup("Bonus Calculator")]
		[Export] public Dictionary<BonusCalculator, float> BonusCalculators;

		/// <summary>
		/// 比较方法，用于实现排序。
		/// </summary>
		/// <param name="other">参与比较的另一个建筑</param>
		/// <returns>比较结果</returns>
        public int CompareTo(Building other)
        {
			return SortOrder.CompareTo(other.SortOrder);
        }

    }
}
