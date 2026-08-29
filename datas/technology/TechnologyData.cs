using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;
using System.Collections.Generic;

namespace SunriseSunset.Data
{
	public class TechnologyData
	{
		public Technology.LockState State;
		public Dictionary<string, int> UndeliveredMaterials;
	}
}
