using Godot;
using SunriseSunset;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class RegionsService : Node
	{
        [Signal] public delegate void RegionCreatedEventHandler(MigrationRegion region);
        [Signal] public delegate void RegionRemoveEventHandler(MigrationRegion region);
        [Signal] public delegate void RegionsListUpdatedEventHandler();
		[Signal] public delegate void CurrentRegionChangedEventHandler(MigrationRegion region);

		[Export] private PackedScene RegionScene;

		/// <summary>
		/// 当前区域的下标。设置此值会切换玩家当前操作的区域。
		/// </summary>
		public int CurrentRegionIndex
		{
			get => _currentRegionIndex;
			set
			{
				_currentRegionIndex = value;
				EmitSignal(SignalName.CurrentRegionChanged, CurrentRegion);
			}
		}

		/// <summary>
		/// 当前正在操作的区域。
		/// </summary>
		public MigrationRegion CurrentRegion
		{
			get => _regions[CurrentRegionIndex];
		}

        private readonly List<MigrationRegion> _regions = [];
        private int _currentRegionIndex = 0;
		private int _nextRegionId = 0;

        public override void _EnterTree()
        {
			// 在存档服务注册数据保存
			SaveService.GetRegions = () =>_regions.Select(region => new Data.Region(region)).ToArray();

			// 从存档中读取区域
			Data.Region[] regions = SaveService.CurrentSave?.Regions ?? [];
			foreach (Data.Region data in regions)
			{
				CreateRegion(data);
			}
        }

		/// <summary>
		/// 根据传入的区域数据创建区域并发出区域列表更新信号。
		/// </summary>
		/// <param name="regionData"></param>
		/// <returns></returns>
		public MigrationRegion CreateRegion(Data.Region regionData = null)
		{
			// 实例化区域场景并添加为子节点
			MigrationRegion region = RegionScene.Instantiate<MigrationRegion>();
            AddChild(region);

			// 添加到区域列表并排序
            _regions.Add(region);
			_regions.Sort();

			// 若区域数据不为空就导入数据
			region.ApplyData(regionData ?? GetDefaultRegionData());

			EmitSignal(SignalName.RegionsListUpdated);
			EmitSignal(SignalName.RegionCreated, region);
			return region;
		}

		/// <summary>
		/// 获取区域ID列表。
		/// </summary>
		/// <returns>区域的ID列表，其顺序有明确意义</returns>
		public List<int> GetRegionsIds()
		{
			return (from region in _regions select region.Id).ToList();
		}

		public bool SelectRegion(MigrationRegion region)
		{
			int index = _regions.IndexOf(region);
			CurrentRegionIndex = index;
			return true;
		}

		private Data.Region GetDefaultRegionData()
		{
			return new Data.Region
			{
				Id = _nextRegionId++
			};
		}
	}
}
