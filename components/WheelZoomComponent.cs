using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class WheelZoomComponent : Node
	{
		[Signal] public delegate void MouseWheelEventHandler(bool isUp);

		public void HandleInput(InputEvent @event)
		{
			if (@event is InputEventMouseButton mouseButton)
			{
				if (mouseButton.ButtonIndex == MouseButton.WheelUp)
					EmitSignal(SignalName.MouseWheel, true);
				if (mouseButton.ButtonIndex == MouseButton.WheelDown)
					EmitSignal(SignalName.MouseWheel, false);
			}
		}

	}
}
