using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class ProductionRecipe : Resource
	{
		[Export] public string RecipeName;
		[Export] public float Duration;
		[Export] public RecipeCondition Condition;
		[Export] public Dictionary<Matter, int> InputMatters;
		[Export] public Dictionary<Matter, int> OutputMatters;
	}
}
