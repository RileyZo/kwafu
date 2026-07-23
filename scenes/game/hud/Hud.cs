using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Hud : Control
	{
		[Export] public Camera Camera;

        public override void _GuiInput(InputEvent @event)
        {
            if (@event is InputEventMouseButton mouseButton &&
                mouseButton.ButtonIndex == MouseButton.Left)
            {
                if (mouseButton.Pressed)
                {
                    Camera.DragStart(mouseButton.GlobalPosition);
                }
                else
                {
                    Camera.DragEnd();
                }  
            }
            Camera.DragMove(GetGlobalMousePosition());
        }
	}
}
