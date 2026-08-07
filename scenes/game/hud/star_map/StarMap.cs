using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class StarMap : Control
	{
        [Export] public Button LockPositionButton;
        [Export] public Button LockRotationButton;

		public CameraService CameraService;

        public override void _Ready()
        {
            CameraService = ServiceFinder.FindService<CameraService>(this);

            LockPositionButton.Toggled += (isPressed) =>
            {
                if (isPressed)
                    CameraService.LockTargetPosition(Vector2.Zero);
                else
                    CameraService.UnlockTargetPosition();
            };

            LockRotationButton.Toggled += (isPressed) =>
            {
                if (isPressed)
                    CameraService.LockTargetRotation();
                else
                    CameraService.UnlockTargetRotation();
            };

            CameraService.LockPositionChanged += (isLock) =>
            {
                LockPositionButton.SetPressedNoSignal(isLock);
            };

            CameraService.LockRotationChanged += (isLock) =>
            {
                LockRotationButton.SetPressedNoSignal(isLock);
            };
        }

        // 暂停/恢复游戏
        public void Pause(bool isPressed) => GetTree().Paused = isPressed;

        // 快进/倒退游戏
        public void FastForward() => Engine.TimeScale *= 2.0f;
		public void Rewind() => Engine.TimeScale *= 0.5f;
    }
}
