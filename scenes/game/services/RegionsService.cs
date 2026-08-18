using Godot;
using SunriseSunset;
using System.Collections.Generic;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class RegionsService : Node
	{
		[Signal] public delegate void RegionsListUpdatedEventHandler();
		[Signal] public delegate void CurrentRegionIndexChangedEventHandler(int index);

		/// <summary>
		/// 所有区域的引用。添加和移除区域时必须对区域进行排序。
		/// </summary>
		public readonly List<Region> Regions = [];
		public int CurrentRegionIndex
		{
			get => _currentRegionIndex;
			set
			{
				_currentRegionIndex = value;
				EmitSignal(SignalName.CurrentRegionIndexChanged, _currentRegionIndex);
			}
		}

		private int _currentRegionIndex = -1;

		/// <summary>
		/// 在服务中注册区域。
		/// </summary>
		/// <param name="region">要注册的区域</param>
		public void RegionRegister(Region region)
		{
			Regions.Add(region);
			Regions.Sort();
			EmitSignal(SignalName.RegionsListUpdated);
		}
	}
}
