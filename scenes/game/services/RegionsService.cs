using Godot;
using SunriseSunset;
using SunriseSunset.Data;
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

		public MigrationRegion CurrentRegion
		{
			get => _regions[CurrentRegionIndex];
		}

        private readonly List<MigrationRegion> _regions = [];
        private int _currentRegionIndex = -1;

        public override void _EnterTree()
        {
			// 在存档服务注册数据保存
			SaveService.GetRegions = () =>_regions.Select(region => new Region(region)).ToArray();

			// 从存档中读取区域
			Region[] regions = SaveService.CurrentSave?.Regions ?? [];
			foreach (Region data in regions)
			{
				RegionRegister(data);
			}
        }

		/// <summary>
		/// 在服务中注册区域。
		/// </summary>
		/// <param name="region">要注册的区域</param>
		public void RegionRegister(Region data)
		{
			MigrationRegion region = RegionScene.Instantiate<MigrationRegion>();
			AddChild(region);
			region.ApplyData(data);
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
