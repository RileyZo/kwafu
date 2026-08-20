using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class IncrementCalculator : Resource
	{
		[Export] public int BaseIncrement;
		[Export] public int[] IncrmentTiers;

		public virtual int CalculatiePopulations(Region region)
		{
			return BaseIncrement;
		}
	}
}
