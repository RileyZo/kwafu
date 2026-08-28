using Godot;
using SunriseSunset;
using SunriseSunset.Data;
using SunriseSunset.Definitions;
using System.Collections.Generic;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class TechnologyService : Node
	{
		[Export(PropertyHint.Dir)] private string TechnologyResourcePath;

		public readonly List<Technology> Technologies = [];

		private readonly Dictionary<Technology, Dictionary<Good, int>> technologyInReseaches = [];

        public override void _EnterTree()
        {
			string[] files = ResourceLoader.ListDirectory(TechnologyResourcePath);
			foreach (string file in files)
			{
				Technologies.Add(ResourceLoader.Load<Technology>(TechnologyResourcePath.PathJoin(file)));
			}
        }
	}
}
