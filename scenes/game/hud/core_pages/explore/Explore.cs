using Godot;

namespace SunriseSunset
{
    public partial class Explore : Control
    {
        [Export] public Vector2 ViewOffset;
        [Export] public Vector2 ViewZoom;
        [Export] public TaskListController TaskListController;
        [Export] public float MaxCreateTime = 180f;

        private RegionsService _regionService;

        public override void _Ready()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);

            var cameraService = ServiceFinder.FindService<CameraService>(this);
            VisibilityChanged += () =>
            {
                if (IsVisibleInTree())
                {
                    cameraService.LockTargetPosition(ViewOffset);
                    cameraService.ResetCameraZoom();
                    cameraService.SetCameraZoom(ViewZoom);
                }
            };
        }

        public void CreateNewRegion()
        {
            MigrationRegion currentRegion = _regionService.CurrentRegion;
            float aliveRatio = (float)currentRegion.CurrentAliveTime / currentRegion.MaxAliveTime;
            float createTime = Mathf.Max(1f, MaxCreateTime * aliveRatio);

            _regionService.CreateRegion();
            TaskListController.CreateExploreTask(createTime);
        }
    }
}