using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TechnologyPanel : Control
	{
        public override void _EnterTree()
        {
            CameraService cameraService = ServiceFinder.FindService<CameraService>(this);
            VisibilityChanged += () =>
            {
                if (IsVisibleInTree())
                {
                    cameraService.LockTargetPosition(Vector2.Zero);
                    cameraService.LockTargetRotation();
                    cameraService.SetCameraZoom(Vector2.One);
                }
                else
                {
                    cameraService.UnlockTargetPosition();
                    cameraService.UnlockTargetRotation();
                }
            };
        }
	}
}
