using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class RecipeCondition : Resource
	{
		public virtual float GetEfficiencyModifier(Region region)
		{
			return 1.0f;
		}
    }
}
