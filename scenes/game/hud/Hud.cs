using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Hud : Control
	{
		[Export] public MouseDragComponent MouseDragComponent;
		[Export] public WheelZoomComponent WheelZoomComponent;

		public override void _GuiInput(InputEvent @event)
		{
			MouseDragComponent.HandleInput(@event);
			WheelZoomComponent.HandleInput(@event);
		}
	}
}
