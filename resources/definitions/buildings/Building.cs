using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Goods;

namespace SunriseSunset.Building
{
	[GlobalClass]
	public partial class Building : Resource
	{
		[Export] public Texture2D Icon;
		[Export] public Texture2D Texture;
		[Export] public string Name;
		[Export] public float Weight; // 需要承重
		[Export] public int Time; // 用时
		[Export] public int MaxLevel; // 最大等级
		[Export] public string Summary; // 简介
		[Export] public string Description; // 功能描述
		[Export] public string ExtraDescription; // 额外描述
		[Export] public Dictionary<Matter, int> Materials; // 耗资
	}
}
