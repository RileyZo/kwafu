using Godot;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class Food : Good
	{
		[Export] public float Energy;
		[Export] public float ShelfLife;
	}
}
