using Godot;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class LivingBuilding : Building
	{
		[Export] public int BaseResidence;
		[Export] public int MaxResidence;
	}
}
