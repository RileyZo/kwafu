using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class ProductionBuilding : Building
	{
		[Export] public ProductionRecipe[] ProductionRecipes;
	}
}
