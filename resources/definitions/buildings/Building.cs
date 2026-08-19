using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Goods;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class Building : Resource
	{
		[Export] public Texture2D Icon;
		[Export] public Texture2D Texture;
		[Export] public string Name;
		[Export] public string Description;
		[Export] public float Weight;
		[Export] public Dictionary<Matter, int> Materials;
	}
}
