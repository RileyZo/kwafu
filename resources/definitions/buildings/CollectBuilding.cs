using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class CollectBuilding : Building
	{
		[Export] public Good[] OutputMatters;
		[Export] public int BaseProduction;
		[Export] public int MaxProduction;
		[Export] public int MaxWorker;
	}
}
