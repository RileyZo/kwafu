using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset.Data
{
	public class TechnologyData
	{
		public Technology.LockState State;
		public Dictionary<string, int> UndeliveredMaterials;

		public TechnologyData() { }

		public TechnologyData(Technology technology)
		{
			State = technology.State;
			UndeliveredMaterials = technology.UndeliveredMaterials
				?.ToDictionary(kvp => kvp.Key.ResourcePath, kvp => kvp.Value);
		}
	}
}
