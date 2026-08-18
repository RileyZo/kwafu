using Godot;
using SunriseSunset;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class RegionsService : Node
	{
		[Signal] public delegate void RegionsListUpdatedEventHandler();
		[Signal] public delegate void CurrentRegionIndexChangedEventHandler(int index);

		[Export] private PackedScene RegionScene;

		public int CurrentRegionIndex
		{
			get => _currentRegionIndex;
			set
			{
				_currentRegionIndex = value;
				EmitSignal(SignalName.CurrentRegionIndexChanged, _currentRegionIndex);
			}
		}

		public Region CurrentRegion
		{
			get => _regions[CurrentRegionIndex];
		}

        private readonly List<Region> _regions = [];
        private int _currentRegionIndex = -1;

		/// <summary>
		/// 在服务中注册区域。
		/// </summary>
		/// <param name="region">要注册的区域</param>
		public void RegionRegister(Region region)
		{
			_regions.Add(region);
			_regions.Sort();
			EmitSignal(SignalName.RegionsListUpdated);
		}

		/// <summary>
		/// 获取区域ID列表。
		/// </summary>
		/// <returns>区域的ID列表，其顺序有明确意义</returns>
		public List<int> GetRegionsIds()
		{
			return (from region in _regions select region.Id).ToList();
		}
	}
}
