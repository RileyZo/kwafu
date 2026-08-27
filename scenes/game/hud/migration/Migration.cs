using Godot;

namespace SunriseSunset
{
    public partial class Migration : Control
    {
        [Export] public Vector2 ViewZoom;

        [Export] private TreeManagement _treeManagement;

        private CameraService _cameraService;
        private RegionsService _regionsService;

        public override void _Ready()
        {
            _cameraService = ServiceFinder.FindService<CameraService>(this);
            _regionsService = ServiceFinder.FindService<RegionsService>(this);

            _regionsService.RegionCreated += OnRegionCreated;
            VisibilityChanged += OnVisibilityChanged;
            OnVisibilityChanged();
        }

        /// <summary>
        /// 当面板可见性发生变化时调用，控制相机的锁定状态和缩放。
        /// </summary>
        private void OnVisibilityChanged()
        {
            if (IsVisibleInTree())
            {
                _cameraService.LockTargetPosition(Vector2.Zero);
                _cameraService.LockTargetShadow();
                _cameraService.ResetCameraZoom();
                _cameraService.SetCameraZoom(ViewZoom);
            }
            else
            {
                _cameraService.UnlockTargetShadow();
            }
        }

        /// <summary>
        /// 当新区域创建时调用，生成对应的树木并绑定选中事件。
        /// </summary>
        /// <param name="region">新创建的区域实例</param>
        private void OnRegionCreated(MigrationRegion region)
        {
            Tree tree = _treeManagement.SpawnTree(region);
            tree.Selected += OnTreeSelected;
        }

        /// <summary>
        /// 当树木被选中时调用，切换当前区域到选中的区域。
        /// </summary>
        /// <param name="region">被选中的区域实例</param>
        private void OnTreeSelected(MigrationRegion region)
        {
            _regionsService.SelectRegion(region);
        }
    }
}