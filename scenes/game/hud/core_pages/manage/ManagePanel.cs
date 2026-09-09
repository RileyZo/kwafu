using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class ManagePanel : Control
	{
		[Signal] public delegate void OpenTechnologyPageEventHandler(Technology technology);

		[Export] public TabContainer PopoutTab;
		[Export] public Label Title;
		[Export] public Label SubTitle;
		[Export] public TabContainer ShowTab;
		[Export] public BuildingSingletonManage BuildingList;
		[Export] public BuildInformation BuildInformation;
		[Export] public RoadInformation RoadInformation;
		[Export] public StartPoint StartPoint;
		[Export] public StartPointInformation StartPointInformation;

		[Export] public Vector2 ViewOffset;
		[Export] public Vector2 ViewZoom;
		public Build Build;
		public Road Road;
		public int FocusStatus;
		public bool DiscoverStartingPoint = false;

		private CameraService _cameraService;
		private RegionsService _regionService;
		private TechnologyService _technologyService;
		private NoticeService _noticeService;
		private bool _isFirsetShow = true;
		public override void _EnterTree()
        {
			_technologyService = ServiceFinder.FindService<TechnologyService>(this);
			_noticeService = ServiceFinder.FindService<NoticeService>(this);
        }
        public override void _Ready()
        {
			// 获取服务
			_cameraService = ServiceFinder.FindService<CameraService>(this);
			_regionService = ServiceFinder.FindService<RegionsService>(this);
			_noticeService = ServiceFinder.FindService<NoticeService>(this);

            // 当面板可见时设置摄像机锁定和偏移
            VisibilityChanged += () =>
			{
				if (IsVisibleInTree())
				{
					_cameraService.LockTargetPosition(ViewOffset);
					_cameraService.UnlockTargetRotation();
					_cameraService.UnlockTargetShadow();
					_cameraService.ResetCameraZoom();
					_cameraService.SetCameraZoom(ViewZoom);
                    if (_isFirsetShow)
                    {
                        _isFirsetShow = false;
                        NoticeWindow window = _noticeService.CreateNoticeWindow();
                        window.ShowNotice(
                            title: "管理区域",
                            messages: ["区域管理可以查看当前区域的建筑图和物资统计。",
                        "你需要先选定节点作为迁徙路接入点才能修建道路。每个建筑都需要能够到达迁徙路接入点。",
                        "建筑的生成效率或者人口上限取决于与特定建筑的距离和当前区域的环境。"]);
                    }
                }
			};
			PopoutTab.CurrentTab = 0;
			_regionService.RegionCreated += CreateRegion;
			_regionService.RegionRemove += RemoveRegion;
			_regionService.CurrentRegionChanged += RegionsChanged;
			
        }
		public void CreateRegion(MigrationRegion migrationRegion)
		{
			migrationRegion.GoodsChanged += OnUpdateInfo;
		}
		public void RemoveRegion(MigrationRegion migrationRegion)
		{
			migrationRegion.GoodsChanged -= OnUpdateInfo;
		}
		public void OnDiscoverStartingPoint()
		{
			DiscoverStartingPoint = true;
		}
		public void ButtonToBuilding(Building building)
		{
			Build.SetBuildBuilding(building);
            if (building is ResearchBuilding researchBuilding)
            {
                _technologyService.RegisterResearchBuilding(Build);
            }
        }
		public void FocusChange(Build _build,Road _road,int _focusStatus) // 伪焦点更改
		{
			if (!DiscoverStartingPoint) // 没有迁入点时
			{
				if(_focusStatus==1){_focusStatus = 3;}
				else _focusStatus = 0;
			}
			Build = _build;
			Road = _road;
			FocusStatus = _focusStatus;
			switch (_focusStatus)
			{
				case 0:
					PopoutTab.CurrentTab = 0;
					break;
				case 1:
					PopoutTab.CurrentTab = 1;
					FocusChangeGiveBuild(_build); // 伪焦点设置
					BuildingList.UpdateInfo(Build); // 信息更新
					break;
				case 2:
					PopoutTab.CurrentTab = 1;
					FocusChangeGiveRoad(_road);
					break;
				case 3:
					PopoutTab.CurrentTab = 1;
					SetStartingPoint(_build);
					break;
			}

		}
		public void FocusChangeGiveBuild(Build _build)
		{
			SubTitle.Text = "承重： " + _build.BearWeight;
			if(_build.DefinitionsBuilding == null)
			{
				Title.Text = "可建造点";
				ShowTab.CurrentTab = 0;
			}
			else
			{
				Title.Text = "建筑信息";
				if (_build.DefinitionsBuilding is AccessPoint accessPoint)
				{
					ShowTab.CurrentTab = 4;
					StartPointInformation.WriteNodeInformation(_build);
				}
				else
				{
					ShowTab.CurrentTab = 1;
					BuildInformation.WriteNodeInformation(_build);
				}
			}
			
			if(!_build.Unlock){SubTitle.Text += "  无法从迁入点到达该处";}
		}
		public void FocusChangeGiveRoad(Road _road)
		{
			Title.Text = "路径信息";
			SubTitle.Text = "桥梁" + _road.Cost;
			ShowTab.CurrentTab = 2;
			RoadInformation.WriteNodeInformation(_road);
			if(!_road.SearchUnlock()){SubTitle.Text += "  无法从迁入点到达该处";}
		}
		public void SetStartingPoint(Build _build)
		{
			Title.Text = "发展之前";
			SubTitle.Text = "";
			ShowTab.CurrentTab = 3;
			StartPoint.SetBuild(_build);
		}
		public void BuildAStartPoint(Build _build)
		{
			DiscoverStartingPoint = true;
			_build.FocusRe();
		}
		private void RegionsChanged(MigrationRegion currentRegion) // 切换区域
		{
			Build?.SetFocus(false);
			Road?.SetFocus(false);
			DiscoverStartingPoint = currentRegion.BuildingGraph.AskDiscoverStartingPoint();
			FocusChange(null,null,0);
		}
		public void OnUpdateInfo()
		{
			FocusChange(Build,Road,FocusStatus);
		}

		public void OpenTechnology(Technology tech)
		{
			EmitSignal(SignalName.OpenTechnologyPage, tech);
		}
    }
}
