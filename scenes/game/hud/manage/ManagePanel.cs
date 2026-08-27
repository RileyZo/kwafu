using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class ManagePanel : Control
	{
		[Export] public TabContainer PopoutTab;
		[Export] public Label Title;
		[Export] public Label SubTitle;
		[Export] public TabContainer ShowTab;
		[Export] public BuildingSingletonManage BuildingList;
		[Export] public BuildInformation BuildInformation;

		[Export] public Vector2 ViewOffset;
		[Export] public Vector2 ViewZoom;
		public Build Build;
		public Road Road;
		public int FocusStatus;

		private CameraService _cameraService;
		private RegionsService _regionService;

        public override void _Ready()
        {
			// 获取服务
			_cameraService = ServiceFinder.FindService<CameraService>(this);
			_regionService = ServiceFinder.FindService<RegionsService>(this);

            // 当面板可见时设置摄像机锁定和偏移
            VisibilityChanged += () =>
			{
				if (IsVisibleInTree())
				{
					_cameraService.LockTargetPosition(ViewOffset);
					_cameraService.ResetCameraZoom();
					_cameraService.SetCameraZoom(ViewZoom);
				}
			};
			PopoutTab.CurrentTab = 0;
        }
		public void ButtonToBuilding(Building building)
		{
			Build.SetBuildBuilding(building);
		}
		public void FocusChange(Build _build,Road _road,int _focusStatus) // 伪焦点更改
		{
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
				ShowTab.CurrentTab = 1;
				BuildInformation.WriteNodeInformation(_build);
			}
		}
		public void FocusChangeGiveRoad(Road _road)
		{
			
		}
		public void _UpdateInfo()
		{
			FocusChange(Build,Road,FocusStatus);
		}

    }
}
