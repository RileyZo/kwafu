using Godot;
using SunriseSunset;
using System.Collections.Generic;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class RegionsService : Node
	{
		[Signal] public delegate void RegionIncreasedEventHandler(Region region);
		[Signal] public delegate void RegionRemovedEventHandler(Region region);
		[Signal] public delegate void CurrentRegionChangedEventHandler(Region region);

		/// <summary>
		/// 所有区域的引用。添加和移除区域时必须对区域进行排序。
		/// </summary>
		public readonly List<Region> Regions = [];
		public Region CurrentRegion
		{
			get => _currentRegion;
			set
			{
				_currentRegion = value;
				EmitSignal(SignalName.CurrentRegionChanged, _currentRegion);
			}
		}

		private Region _currentRegion = null;

		/// <summary>
		/// 在服务中注册区域。
		/// </summary>
		/// <param name="region">要注册的区域</param>
		public void RegionRegister(Region region)
		{
			Regions.Add(region);
			Regions.Sort();
			EmitSignal(SignalName.RegionIncreased, region);
		}
	}
}
