using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Hud : Control
	{
        [Signal] public delegate void DragStartEventHandler();
        [Signal] public delegate void DragEndEventHandler();
        [Signal] public delegate void DragMoveEventHandler(Vector2 mouseOffset);
        [Signal] public delegate void WheelInputEventHandler(bool isUp);

        private Vector2 _startDragMousePosition;

        public override void _GuiInput(InputEvent @event)
        {
            if (@event is InputEventMouseButton mouseButton)
            {
                switch (mouseButton.ButtonIndex)
                {
                    case MouseButton.Left:
                        if (mouseButton.Pressed)
                        {
                            _startDragMousePosition = mouseButton.GlobalPosition;
                            EmitSignal(SignalName.DragStart);
                        }
                        else
                        {
                            EmitSignal(SignalName.DragEnd);
                        }
                        break;
                    case MouseButton.WheelUp:
                        EmitSignal(SignalName.WheelInput, true);
                        break;
                    case MouseButton.WheelDown:
                        EmitSignal(SignalName.WheelInput, false);
                        break;
                }
            }

            Vector2 mouseOffset = GetGlobalMousePosition() - _startDragMousePosition;
            EmitSignal(SignalName.DragMove, mouseOffset);
        }
	}
}
