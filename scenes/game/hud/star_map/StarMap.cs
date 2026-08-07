using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class StarMap : Control
	{
		[Signal] public delegate void SyncPositionEventHandler(bool isEnabled);
		[Signal] public delegate void SyncRotationEventHandler(bool isEnabled);
		[Signal] public delegate void ResetPositionEventHandler();

		public void OnSyncPositionButtonPressed(bool isEnabled) => EmitSignal(SignalName.SyncPosition, isEnabled);
		public void OnSyncRotationButtonPressed(bool isEnabled) => EmitSignal(SignalName.SyncRotation, isEnabled);
		public void OnResetPositionButtonPressed() => EmitSignal(SignalName.ResetPosition);

        public void Pause(bool isPressed) => GetTree().Paused = isPressed;

		public void FastForward() => Engine.TimeScale *= 2.0f;
		public void Rewind() => Engine.TimeScale *= 0.5f;
    }
}
