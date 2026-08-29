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
		[Signal] public delegate void RegionMetEventHandler(int regionId, MigrationRegion region);//相遇信号
		[Signal] public delegate void RegionLeftEventHandler(int regionId, MigrationRegion region);//分离信号
		[Signal] public delegate void TreeManagementReadyEventHandler(TreeManagement treeManagement);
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
		private HashSet<int> _meetingRegionIds = new();//当前正在相遇的区域id集合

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

		private TreeManagement _treeManagement;
		/// <summary>
		/// 获取或设置树木管理节点引用
		/// </summary>
		public TreeManagement TreeManagement
		{
			get => _treeManagement;
			set
			{
				_treeManagement = value;
				EmitSignal(SignalName.TreeManagementReady, value);
			}
		}
		/// <summary>
        /// 通知队伍与区域相遇。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        /// <param name="region">区域实例</param>
        public void NotifyRegionMet(int regionId, MigrationRegion region)
        {
            if (_meetingRegionIds.Add(regionId))
            {
                EmitSignal(SignalName.RegionMet, regionId, region);
            }
        }
		/// <summary>
        /// 通知队伍与区域分离。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        /// <param name="region">区域实例</param>
        public void NotifyRegionLeft(int regionId, MigrationRegion region)
        {
            if (_meetingRegionIds.Remove(regionId))
            {
                EmitSignal(SignalName.RegionLeft, regionId, region);
            }
        }

        /// <summary>
        /// 检查区域是否正在与队伍相遇。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        /// <returns>是否正在相遇</returns>
        public bool IsRegionMeeting(int regionId)
        {
            return _meetingRegionIds.Contains(regionId);
        }

        /// <summary>
        /// 获取所有正在相遇的区域ID列表。
        /// </summary>
        public List<int> GetMeetingRegionIds()
        {
            return _meetingRegionIds.ToList();
        }

        /// <summary>
        /// 清除所有相遇状态。
        /// </summary>
        public void ClearAllMeetings()
        {
            foreach (int regionId in _meetingRegionIds)
            {
                var region = GetRegionById(regionId);
                if (region != null)
                {
                    EmitSignal(SignalName.RegionLeft, regionId, region);
                }
            }
            _meetingRegionIds.Clear();
        }

        /// <summary>
        /// 根据ID获取区域。
        /// </summary>
        public MigrationRegion GetRegionById(int regionId)
        {
            return _regions.FirstOrDefault(r => r.Id == regionId);
        }
	}
}
