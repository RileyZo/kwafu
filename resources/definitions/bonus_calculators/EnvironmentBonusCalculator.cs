using Godot;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class EnvironmentBonusCalculator : BonusCalculator
	{
		[Export] public Curve BonusCurve;

		public override float CalculateBonus(MigrationRegion region, Building[] adjacentBuildings)
		{
			float result = BonusCurve.SampleBaked(region.CurrentAliveTime / region.MaxAliveTime);
			return Mathf.Min(result, 1.0f);
		}
    }
}
