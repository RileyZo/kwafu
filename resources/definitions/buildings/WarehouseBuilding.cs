using Godot;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class WarehouseBuilding : Building
	{
		[Export] public int BaseCapacity;
		[Export] public int MaxCapacity;
	}
}
