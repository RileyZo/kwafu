using Godot;

namespace SunriseSunset
{
    public partial class Explore : Control
    {
        [Export] public Vector2 ViewOffset;
        [Export] public Vector2 ViewZoom;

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
            _regionService.CreateRegion();
        }
    }
}