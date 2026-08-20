using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class ProductionBuilding : Building
	{
		[Export] public int MaxWoker;
        [Export] public float BaseDuration;
        [Export] public float MinDuration;
        [Export] public Dictionary<Matter, int> InputMatters;
        [Export] public Dictionary<Matter, int> OutputMatters;
    }
}
