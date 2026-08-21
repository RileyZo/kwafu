using Godot;

namespace SunriseSunset
{
    public partial class Explore : Control
    {
        [Export] public Vector2 ViewOffset;
        [Export] public Vector2 ViewZoom;

        public override void _Ready()
        {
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
    }
}