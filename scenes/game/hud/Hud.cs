using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Hud : Control
	{
		[Export] public Camera Camera;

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
                            Camera.DragStart();
                        }
                        else
                        {
                            Camera.DragEnd();
                        }
                        break;
                    case MouseButton.WheelUp:
                        Camera.ChangeZoom(true);
                        break;
                    case MouseButton.WheelDown:
                        Camera.ChangeZoom(false);
                        break;
                }
            }

            Vector2 mouseOffset = GetGlobalMousePosition() - _startDragMousePosition;
            Camera.DragMove(mouseOffset);
        }
	}
}
