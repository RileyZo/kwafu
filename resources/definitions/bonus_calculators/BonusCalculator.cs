using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class BonusCalculator : Resource
	{
		public virtual float CalculateBonus(MigrationRegion region)
		{
			return 1.0f;
		}
	}
}
