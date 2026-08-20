using Godot;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class LivingBuilding : Building
	{
		[Export] public IncrementCalculator IncrementCalculator;
	}
}
