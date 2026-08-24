using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class ManagePanel : Control
	{
		[Export] public Vector2 ViewOffset;
		[Export] public Vector2 ViewZoom;

		private CameraService _cameraService;
		private RegionsService _regionService;

        public override void _Ready()
        {
			// 获取服务
			_cameraService = ServiceFinder.FindService<CameraService>(this);
			_regionService = ServiceFinder.FindService<RegionsService>(this);

            // 连接区域变动信号
            _regionService.RegionsListUpdated += OnRegionListUpdated;
            _regionService.CurrentRegionChanged += OnCurrentRegionChanged;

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
        }

		public void BuildABuilding(Building Res)
		{
			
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
