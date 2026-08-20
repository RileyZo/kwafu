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

        public override void _Ready()
        {
			_cameraService = ServiceFinder.FindService<CameraService>(this);

			VisibilityChanged += () =>
			{
				if (IsVisibleInTree())
				{
					_cameraService.LockTargetPosition(ViewOffset);
					_cameraService.ResetCameraZoom();
					_cameraService.SetCameraZoom(ViewZoom);
				}
				else
				{
					_cameraService.LockTargetPosition(Vector2.Zero);
				}
			};
        }
		public void BuildABuilding(Building Res)
		{
			
		}
	}
}
