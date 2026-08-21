using Godot;

namespace SunriseSunset
{
    public partial class Explore : Control
    {
        
        [Signal]public delegate void CreateTaskEventHandler();

        [ExportGroup("Camera Settings")]
        [Export] public Vector2 ViewOffset;
        [Export] public Vector2 ViewZoom;

        [ExportGroup("Task Components")]
        [Export] private TaskCreationPanel _taskCreationPanel;
        [Export] private TaskListController _taskListController;

        private CameraService _cameraService;

        public override void _Ready()
        {
            _cameraService = ServiceFinder.FindService<CameraService>(this);
            UpdateCameraVisibility();
            VisibilityChanged += OnVisibilityChanged;
        }

        private void CreateTaskButton()
        {
            _taskCreationPanel.Open();
            EmitSignal(SignalName.CreateTask);
        }

        private void OnVisibilityChanged()
        {
            UpdateCameraVisibility();
        }

        private void UpdateCameraVisibility()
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
        }
    }
}