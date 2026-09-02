using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildingGraphManager : TabContainer
	{
        [Signal]public delegate void FocusChangeToManagePanelEventHandler(Build _build,Road _road,int _focusStatus);
        [Signal]public delegate void UpdateInfoEventHandler();
        [Signal]public delegate void DiscoverStartingPointEventHandler();
        [Signal]public delegate void RegionsChangedSignalEventHandler();

        [Export] private PackedScene BuildingGraphScene;

        private RegionsService _regionService;
        private bool AccessPoint;
        private Dictionary<MigrationRegion, BuildingGraph> _regionMap = [];

        public override void _EnterTree()
        {
            // 获取区域服务引用
            _regionService = ServiceFinder.FindService<RegionsService>(this);

            // 连接信号
            _regionService.RegionCreated += RegionCreated;
            _regionService.RegionRemove += RegionRemove;
            _regionService.CurrentRegionChanged += RegionsChanged;

            _regionService.CreateRegion();
            Visible = true;
        }
        public void FocusChange(Build _build,Road _road,int _focusStatus)
        {
            EmitSignal(SignalName.FocusChangeToManagePanel,_build,_road,_focusStatus); // 0无选中，1建造节点，2路径
        }
        public void OnUpdateInfo()
		{
			EmitSignal(SignalName.UpdateInfo);
		}
        public void OnDiscoverStartingPoint()
		{
			EmitSignal(SignalName.DiscoverStartingPoint);
		}
        private void RegionCreated(MigrationRegion region) // 新建区域
        {
            BuildingGraph BuildingGraph = BuildingGraphScene.Instantiate<BuildingGraph>();
            AddChild(BuildingGraph);
            BuildingGraph.CallDeferred(nameof(BuildingGraph.CreateBuildGraph),20);
            region.BuildingGraph = BuildingGraph;
            _regionMap.Add(region, BuildingGraph);
            BuildingGraph.FocusChangeToRegionsManager += FocusChange;
            BuildingGraph.UpdateInfo += OnUpdateInfo;
            BuildingGraph.DiscoverStartingPoint += OnDiscoverStartingPoint;
        }
        private void RegionRemove(MigrationRegion region) // 销毁区域
        {
            region.BuildingGraph.FocusChangeToRegionsManager -= FocusChange;
            region.BuildingGraph.UpdateInfo -= OnUpdateInfo;
            region.BuildingGraph.DiscoverStartingPoint -= OnDiscoverStartingPoint;
            _regionMap.Remove(region);
        }
        
        private void RegionsChanged(MigrationRegion currentRegion) // 切换当前区域
        {
            EmitSignal(SignalName.RegionsChangedSignal);
            _regionMap[currentRegion].Show();
        }
	}
}
