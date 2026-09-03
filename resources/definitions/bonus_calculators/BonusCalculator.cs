using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public abstract partial class BonusCalculator : Resource
	{
		public abstract float CalculateBonus(MigrationRegion region, Building[] adjacentBuildings);
	}
}
