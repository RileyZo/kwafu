using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class Technology : Resource
	{
		[Export] public string Name;
		[Export] public Texture2D Icon;
		[Export] public Technology FrontierTechnology;
		[Export] public Dictionary<Good, int> ResearchMaterials;
		[Export] public Array<Building> UnlockBuildings;
		[Export] public ResearchBuilding StationNeeded;

		public enum LockState { Locking, Unlocked, Unlocking };

		public LockState State = LockState.Locking;
		public float UnlockProgress = 0;
    }
}
