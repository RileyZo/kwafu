using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TechnologyPanel : Control
	{
		[Signal] public delegate void ClosedEventHandler();

		[Export] private ScrollContainer ScrollContainer;

		private Vector2I _dragStartScroll;

		public void Open()
		{
			Show();
		}

		public void Close()
		{
			EmitSignal(SignalName.Closed);
		}

		public void OnDragStart()
		{
			_dragStartScroll = new Vector2I(
				ScrollContainer.ScrollHorizontal,
				ScrollContainer.ScrollVertical
			);
		}

		public void OnDragMove(Vector2 offset)
		{
			ScrollContainer.ScrollHorizontal = _dragStartScroll.X - (int)offset.X;
			ScrollContainer.ScrollVertical = _dragStartScroll.Y - (int)offset.Y;
		}
	}
}
