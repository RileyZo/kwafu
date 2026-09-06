using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class TechnologyPanel : Control
	{
        [Export] private TechnologyContainer TechnologyContainer;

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

        public void OnOpenTechnologyPanel(Technology technology)
        {
            Show();
            TechnologyContainer.SelectTechnologyNode(technology);
        }
	}
}
