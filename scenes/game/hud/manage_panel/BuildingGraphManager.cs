using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildingGraphManager : TabContainer
	{
        [Signal]public delegate void FocusChangeToManagePanelEventHandler(Build _build,Road _road,int _focusStatus);
		private RegionsService _regionService;
		private PackedScene a = GD.Load<PackedScene>("res://scenes/game/hud/building_system/BuildingGraph.tscn");

        private Dictionary<MigrationRegion, BuildingGraph> _regionMap = [];

        public override void _Ready()
        {
            // 获取区域服务引用
            _regionService = ServiceFinder.FindService<RegionsService>(this);

            // 连接信号
            _regionService.RegionCreated += RegionCreated;
            _regionService.RegionRemove += RegionRemove;
            _regionService.CurrentRegionChanged += RegionsChanged;
            _regionService.CreateRegion();
            _regionService.CreateRegion();
            _regionService.CreateRegion();
            _regionService.CreateRegion();
        }
        public void FocusChange(Build _build,Road _road,int _focusStatus)
        {
            
        }

        private void RegionCreated(MigrationRegion region) // 新建区域
        {
            BuildingGraph BuildingGraph = a.Instantiate<BuildingGraph>();
            AddChild(BuildingGraph);
            BuildingGraph.CallDeferred(nameof(BuildingGraph.CreateBuildGraph),20);
            region.BuildingGraph = BuildingGraph;
            _regionMap.Add(region, BuildingGraph);
        }
        private void RegionRemove(MigrationRegion region) // 销毁区域
        {
            //region.FocusChangeToRegionsManager -= FocusChange;
            _regionMap.Remove(region);
        }
        
        private void RegionsChanged(MigrationRegion currentRegion) // 切换当前区域
        {
            _regionMap[currentRegion].Show();
        }
	}
}
