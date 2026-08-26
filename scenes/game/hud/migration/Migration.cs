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

		private void OnRegionCreated(MigrationRegion region)
		{
			Tree tree = _treeManagement.SpawnTree(region);
			tree.Selected += OnTreeSelected;
		}
		private void OnTreeSelected(MigrationRegion region)
		{
			_regionsService.SelectRegion(region);
		}
	}
}