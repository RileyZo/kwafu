using Godot;

namespace SunriseSunset
{
    public partial class Explore : Control
    {
        [Export] public Vector2 ViewOffset;
        [Export] public Vector2 ViewZoom;
        [Export] public TaskListController TaskListController;
        [Export] public float MaxCreateTime = 180f;

        [ExportGroup("冷却时间")]
        [Export] public float CoolDownTime = 5f;
        [Export] private Timer _coolDownTimer;

        private RegionsService _regionService;

        public override void _Ready()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
            _coolDownTimer.WaitTime = CoolDownTime;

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
            if (_coolDownTimer.TimeLeft > 0)
            {
                return;
            }

            MigrationRegion currentRegion = _regionService.CurrentRegion;
            float aliveRatio = (float)currentRegion.CurrentAliveTime / currentRegion.MaxAliveTime;
            float createTime = Mathf.Max(1f, MaxCreateTime * aliveRatio);

            _regionService.CreateRegion();
            TaskListController.CreateExploreTask(createTime);

            _coolDownTimer.Start(CoolDownTime);
        }
    }
}