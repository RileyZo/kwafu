using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class RegionsManager : TabContainer
	{
		private RegionsService _regionService;

        public override void _EnterTree()
        {
            // 获取区域
            _regionService = ServiceFinder.FindService<RegionsService>(this);

            // 连接信号
            _regionService.RegionsListUpdated += OnRegionListUpdated;
            _regionService.CurrentRegionChanged += OnCurrentRegionChanged;
        }

        // 当区域列表更新时
        private void OnRegionListUpdated()
        {

        }

        // 当玩家切换了当前区域时
        private void OnCurrentRegionChanged(MigrationRegion currentRegion)
        {

        }
	}
}
